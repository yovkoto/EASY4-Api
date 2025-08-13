namespace Light.Easy.Srg.Web.Hubs.Base
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.Domain.Classes.DTO;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming.Errors;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing;
    using Light.Easy.Srg.Domain.Classes.ThreadSafe;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Threading.Tasks;

    public abstract class HubSenderBase<THub, TStatisticsTracker, TStatistics> : IHubSender<TStatisticsTracker, TStatistics>
        where THub : Hub
        where TStatistics : StatisticsBase, new()
        where TStatisticsTracker : StatisticsTrackerBase<TStatistics>
    {
        private static int statisticsLogIntervalMiliseconds;
        private SynchronizedStringMap WindowToConnectionIds = new SynchronizedStringMap();
        private SynchronizedStringMap ConnectionToWindowIds = new SynchronizedStringMap();

        private SynchronizedDictionary<string, OutgoingMessageState> Communication = new SynchronizedDictionary<string, OutgoingMessageState>();

        protected readonly ILogger<HubSenderBase<THub, TStatisticsTracker, TStatistics>> logger;

        public IHubContext<THub> HubContext { get; }

        public abstract TStatisticsTracker StatisticsTracker { get; }

        public abstract string Name { get; }

        public HubSenderBase(IHubContext<THub> hubContext, ILogger<HubSenderBase<THub, TStatisticsTracker, TStatistics>> logger)
        {
            HubContext = hubContext;
            this.logger = logger;

            StartBackgroundTasks();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void SetConnection(string windowId, string connectionId)
        {
            WindowToConnectionIds[windowId] = connectionId;
            ConnectionToWindowIds[connectionId] = windowId;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void RemoveConnection(string connectionId)
        {
            ConnectionToWindowIds.Remove(connectionId);
            WindowToConnectionIds.RemoveByValue(connectionId);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private async Task EnqueueCommunication(CommunicationIdentifier commId, OutgoingMessageState comm)
        {
            var sendAction = comm.SendAction;

            Communication.Set(commId.UniqueKey, comm);

            await Task.Run(sendAction);
        }

        public void OnConnect()
        {
            StatisticsTracker.TotalConnections.Increment();
        }

        public void OnDisconnect(string connectionId)
        {
            this.RemoveConnection(connectionId);

            StatisticsTracker.TotalDisconnects.Increment();
        }

        public void Identify(string windowId, string connectionId)
        {
            logger.LogInformation($"{windowId} identified itself as {connectionId}.");

            this.SetConnection(windowId, connectionId);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetConnectionId(string windowId) => WindowToConnectionIds[windowId];

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetWindowId(string connectionId) => ConnectionToWindowIds[connectionId];

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool HasConnectionId(string connectionId) => ConnectionToWindowIds.Contains(connectionId);

        public async Task SendMessage(CommunicationIdentifier commId, ERequestType communicationType, SRGOutgoingMessage message)
        {
            var connectionId = this.GetConnectionId(commId.WindowId);

            var oms = new OutgoingMessageState()
            {
                OutgoingMessage = message,
                SendAction = async () =>
                {
                    await HubContext
                            .Clients
                            .Client(connectionId)
                            .SendAsync("HandleMessage", communicationType, message);
                }
            };

            await EnqueueCommunication(commId, oms);

            StatisticsTracker.Outgoing.Increment(communicationType);
            StatisticsTracker.TotalOutgoingCount.Increment();

            //TODO: Figure out a way to size the dynamic payload property.
            //StatisticsTracker.TotalOutgoingSize.Increment(message.Data.Length);
        }

        public void HandleAckReceived(CommunicationIdentifier commId)
        {
            var key = commId.UniqueKey;

            Communication.Operate(() =>
            {
                if (Communication.ContainsUnsafe(key))
                {
                    var comm = this.Communication[key];

                    comm.HasAckReceived = true;
                }
            });

            commId.LogInformation(logger, "ACK1 (Received) from client.");

            StatisticsTracker.TotalACK1s.Increment();
        }

        public void HandleAckSuccess(CommunicationIdentifier commId)
        {
            var key = commId.UniqueKey;

            Communication.Remove(key);

            commId.LogInformation(logger, "ACK2 (Success) from client.");

            StatisticsTracker.TotalACK2s.Increment();
        }

        public void HandleNackFailure(CommunicationIdentifier commId, Nack nack)
        {
            var communicationKey = commId.UniqueKey;

            SRGOutgoingMessage outgoingMessage = null;
            var hasOutgoingMessage = false;

            Communication.Operate(() =>
            {
                outgoingMessage = Communication
                                                .RetrieveOrDefaultUnsafe(commId.CommunicationChainId)?
                                                .OutgoingMessage;

                var oms = Communication.RetrieveOrDefaultUnsafe(commId.CommunicationChainId);

                hasOutgoingMessage = oms != null;

                if (hasOutgoingMessage)
                {
                    outgoingMessage = oms.OutgoingMessage;
                }

                Communication.RemoveUnsafe(communicationKey);
            });

            var nackId = Guid.NewGuid();

            var nackKey = $"{nackId}_{communicationKey}";

            var outgoingMessageLogString = hasOutgoingMessage
                ? $"\r\n{JsonConvert.SerializeObject(outgoingMessage)}"
                : "Null";

            commId.LogError(logger, $"{nackId} NACK source outgoing message:{outgoingMessageLogString}");


            commId.LogError(logger, $"{nackId} NACK from client, failure info received:\r\n{JsonConvert.SerializeObject(nack)}");


            StatisticsTracker.TotalNacks.Increment();
        }

        public async Task SendMessage(string windowId, string communicationChainId, ERequestType communicationType, SRGOutgoingMessagePayload payload)
        {
            var connectionId = this.GetConnectionId(windowId);

            var message = new SRGOutgoingMessage()
            {
                CommunicationChainId = communicationChainId,
                Type = communicationType,
                Payload = payload
            };

            await HubContext.Clients.Client(connectionId).SendAsync("HandleMessage", communicationType, message);

            StatisticsTracker.TotalOutgoingCount.Increment();
        }

        public virtual object RenderStatistics(TStatistics statistics)
        {

            StatisticsTracker.LoadStatistics(statistics);

            statistics.CurrentConnections = ConnectionToWindowIds.Count;
            statistics.CurrentWindows = WindowToConnectionIds.Count;

            statistics.CurrentCommunication = Communication.Count;

            return statistics;
        }

        public object RenderStatistics() => RenderStatistics(new TStatistics());

        public virtual void Purge()
        {
            ConnectionToWindowIds.Clear();
            WindowToConnectionIds.Clear();
            Communication.Clear();
        }

        public virtual void StartBackgroundTasks()
        {
            Task.Run(() =>
            {
                statisticsLogIntervalMiliseconds = HubProvider.Configuration.Backend.StatisticsLogIntervalMinutes * 1000 * 60;
                logger.LogInformation($"Starting stats logging background task, logging interval: {statisticsLogIntervalMiliseconds} miliseconds...");

                while (true)
                {
                    Thread.Sleep(statisticsLogIntervalMiliseconds);
                    logger.LogInformation($"[Sender stats] @ {DateTime.Now}:\r\n{JsonConvert.SerializeObject(RenderStatistics())}");
                }
            });
        }
    }
}
