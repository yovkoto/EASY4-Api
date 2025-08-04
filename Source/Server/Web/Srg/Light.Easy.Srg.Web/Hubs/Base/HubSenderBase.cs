namespace Light.Easy.Srg.Web.Hubs.Base
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.Domain.Classes.DTO;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public abstract class HubSenderBase<THub, TStatisticsTracker, TStatistics> : IHubSender<TStatisticsTracker, TStatistics>
        where THub : Hub
        where TStatistics : StatisticsBase
        where TStatisticsTracker: StatisticsTrackerBase<TStatistics>
    {
        private Dictionary<string, string> WindowToConnectionIds = new Dictionary<string, string>();
        private Dictionary<string, string> ConnectionToWindowIds = new Dictionary<string, string>();

        private Dictionary<string, OutgoingMessageState> Communication = new Dictionary<string, OutgoingMessageState>();

        private object communicationLockObject = new object();
        private object connectionLockObject = new object();

        protected readonly ILogger<HubSenderBase<THub, TStatisticsTracker, TStatistics>> logger;

        public IHubContext<THub> HubContext { get; }

        public abstract TStatisticsTracker StatisticsTracker { get; }

        public abstract string Name { get; }   

        public HubSenderBase(IHubContext<THub> hubContext, ILogger<HubSenderBase<THub, TStatisticsTracker, TStatistics>> logger)
        {
            HubContext = hubContext;
            this.logger = logger;
        }

        private void SetConnection(string windowId, string connectionId)
        {
            lock (connectionLockObject)
            {
                WindowToConnectionIds[windowId] = connectionId;
                ConnectionToWindowIds[connectionId] = windowId;
            }
        }

        private void RemoveConnection(string connectionId)
        {
            lock (connectionLockObject)
            {
                if (ConnectionToWindowIds.ContainsKey(connectionId))
                {
                    var windowId = ConnectionToWindowIds[connectionId];
                    ConnectionToWindowIds.Remove(connectionId);
                }
            }
        }

        private void MutateCommunication(CommunicationIdentifier commId, Action mutator)
        {
            lock (communicationLockObject)
            {
                mutator();
            }
        }

#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
        private async Task EnqueueCommunication(CommunicationIdentifier commId, Action sendAction)
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        {
            this.MutateCommunication(commId, () =>
            {
                var comm = new OutgoingMessageState()
                {
                    SendAction = sendAction
                };

                sendAction();
            });
        }

        public void OnConnect()
        {
            this.StatisticsTracker.TotalConnections.Increment();
        }

        public void OnDisconnect(string connectionId)
        {
            this.RemoveConnection(connectionId);

            this.StatisticsTracker.TotalDisconnects.Increment();
        }

        public void Identify(string windowId, string connectionId)
        {
            this.logger.LogInformation($"{windowId} identified itself as {connectionId}.");

            this.SetConnection(windowId, connectionId);
        }

        public string GetConnectionId(string windowId)
        {
            lock (connectionLockObject)
            {
                return WindowToConnectionIds[windowId];
            }
        }

        public string GetWindowId(string connectionId)
        {
            lock (connectionLockObject)
            {
                return ConnectionToWindowIds[connectionId];
            }
        }

        public async Task SendMessage(CommunicationIdentifier commId, ERequestType communicationType, OutgoingMessage message)
        {
            var connectionId = this.GetConnectionId(commId.WindowId);

            await EnqueueCommunication(
                                        commId,
                                        async () => { await HubContext.Clients.Client(connectionId).SendAsync("HandleMessage", communicationType, message); }
                                      );

            this.StatisticsTracker.Outgoing.Increment(communicationType);
            this.StatisticsTracker.TotalOutgoingCount.Increment();
            this.StatisticsTracker.TotalOutgoingSize.Increment(message.Data.Length);
        }

        public void HandleAckReceived(CommunicationIdentifier commId)
        {
            MutateCommunication(commId, () =>
            {
                var key = commId.UniqueKey;

                if (this.Communication.ContainsKey(key))
                {
                    var comm = this.Communication[key];

                    comm.HasAckReceived = true;
                }

                commId.LogInformation(logger, "ACK1 (Received) from client.");
            });

            this.StatisticsTracker.TotalACK1s.Increment();
        }

        public void HandleAckSuccess(CommunicationIdentifier commId)
        {
            MutateCommunication(commId, () =>
            {
                var key = commId.UniqueKey;

                if (this.Communication.ContainsKey(key))
                {
                    this.Communication.Remove(key);
                }

                commId.LogInformation(logger, "ACK2 (Success) from client.");
            });

            this.StatisticsTracker.TotalACK2s.Increment();
        }

        public void HandleNackFailure(CommunicationIdentifier commId, Nack nack)
        {
            MutateCommunication(commId, () =>
            {
                var key = commId.UniqueKey;

                if (this.Communication.ContainsKey(key))
                {
                    this.Communication.Remove(key);
                }

                commId.LogError(logger, $"NACK from client, failure info received:\r\n{JsonConvert.SerializeObject(nack)}");
            });

            this.StatisticsTracker.TotalNacks.Increment();
        }

        public async Task SendMessage(string windowId, string communicationChainId, ERequestType communicationType, string data)
        {
            var connectionId = this.GetConnectionId(windowId);

            var message = new OutgoingMessage()
            {
                CommunicationChainId = communicationChainId,
                Data = data
            };

            await HubContext.Clients.Client(connectionId).SendAsync("HandleMessage", communicationType, message);

            this.StatisticsTracker.TotalOutgoingCount.Increment();
        }

        public virtual object RenderStatistics(TStatistics statistics)
        {
            this.StatisticsTracker.LoadStatistics(statistics);

            lock (this.connectionLockObject)
            {
                statistics.CurrentConnections = this.ConnectionToWindowIds.Count;
                statistics.CurrentWindows = this.WindowToConnectionIds.Count;
            }

            lock (this.communicationLockObject)
            {
                statistics.CurrentCommunication = this.Communication.Count;
            }

            return statistics;
        }
    }
}
