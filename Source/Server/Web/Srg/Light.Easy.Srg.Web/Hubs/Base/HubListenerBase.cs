namespace Light.Easy.Srg.Web.Hubs.Base
{
    using Light.Easy.Srg.Domain.Classes.DTO;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming.Errors;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Threading.Tasks;
    using STJson = System.Text.Json;

    public abstract class HubListenerBase<TStatisticsTracker, TStatistics> : Hub
        where TStatisticsTracker : StatisticsTrackerBase<TStatistics>
        where TStatistics : StatisticsBase
    {
        protected readonly ILogger<HubListenerBase<TStatisticsTracker, TStatistics>> logger;

        protected readonly IHubSender<TStatisticsTracker, TStatistics> Sender;
        protected string ConnectionId => Context.ConnectionId;
        protected string WindowId => Sender.GetWindowId(ConnectionId);

        public HubListenerBase(ILogger<HubListenerBase<TStatisticsTracker, TStatistics>> logger)
        {
            Sender = HubProvider.GetSender<TStatisticsTracker, TStatistics>(GetType());
            this.logger = logger;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void HandleDisconnectWithException(string connectionId, Exception exception)
        {
            var statisticsTracker = Sender.StatisticsTracker;

            if (
                    exception is OperationCanceledException ocex
                    && ocex.Message.StartsWith("Client hasn't sent a message/ping within the configured ClientTimeoutInterval")
               )
            {
                //Is it a ghost disconnect?
                var isKnownConnection = Sender.HasConnectionId(connectionId);

                if (isKnownConnection)
                {
                    statisticsTracker.TotalRealInactivityDisconnects.Increment();
                    this.logger.LogWarning($"REAL inactivity disconnect by {connectionId}");
                }
                else
                {
                    statisticsTracker.TotalGhostInactivityDisconnects.Increment();
                    this.logger.LogInformation($"Ghost inactivity disconnet by {connectionId}");
                }

                return;
            }

            statisticsTracker.TotalOtherDisconnectsWithException.Increment();
            this.logger.LogError(exception, $"{connectionId} Disconnect with exception occured");
        }

        public abstract Task ProcessMessageInner(SRGIncomingMessage message);

        public async Task ProcessMessage(SRGIncomingMessage message)
        {
            var communicationType = message.Type;

            var statisticsTracker = this.Sender.StatisticsTracker;

            statisticsTracker.Incoming.Increment(communicationType);
            statisticsTracker.TotalIncomingCount.Increment();

            //Disable the size tracking for now, until a good  & fast mechanism is found for sizing dyniamic objects.
            //statisticsTracker.TotalIncomingSize.Increment(message.Payload.Length);

            await ProcessMessageInner(message);
        }

        public override async Task OnConnectedAsync()
        {
            this.logger.LogInformation($"Connection established by {ConnectionId}");

            Sender.OnConnect();

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var connId = ConnectionId;

            if (exception != null)
            {
                HandleDisconnectWithException(connId, exception);
            }
            else
            {
                this.logger.LogInformation($"{connId} disconnected.");
            }

            Sender.OnDisconnect(connId);

            await base.OnDisconnectedAsync(exception);
        }

        public void Identify(IdenitifiactionRequest idenitifiactionRequest)
        {
            Sender.Identify(idenitifiactionRequest.WindowId, ConnectionId);
        }

        public void AckReceived(string communicationChainId)
        {
            var id = new CommunicationIdentifier(WindowId, communicationChainId);

            Sender.HandleAckReceived(id);
        }

        public void AckSuccess(string communicationChainId)
        {
            var id = new CommunicationIdentifier(WindowId, communicationChainId);

            Sender.HandleAckSuccess(id);
        }

        public void NackFailure(Nack nack)
        {
            var communicationChainId = nack.CommunicationChainId;

            var id = new CommunicationIdentifier(WindowId, communicationChainId);

            Sender.HandleNackFailure(id, nack);
        }

        public void HandleUIException(UIExceptionDto uIExceptionDto)
        {
            var uiException = uIExceptionDto.Exception;
            var payload = uIExceptionDto.Payload;

            var sb = new StringBuilder($"{ConnectionId}/{WindowId}: UI Exception received.");

            //NOTE: Do NOT change the serializer to Newtonsoft.Json.
            //Their serializer fails miserably when trying to serialize an object that 
            //came through SignalR (e.g., was already deserialized to object and is now a JObject or smth.).

            var serializationOptions = new STJson.JsonSerializerOptions()
            {
                WriteIndented = true,
                NewLine = "\r\n"
            };

            if (uiException != null)
            {
                sb.AppendLine("Exception:");
                sb.AppendLine(STJson.JsonSerializer.Serialize(uiException, serializationOptions));
            }

            if (payload != null)
            {
                sb.AppendLine("Auxiliary payload:");
                sb.AppendLine(STJson.JsonSerializer.Serialize(payload, serializationOptions));
            }

            this.logger.LogError(sb.ToString());
        }
    }
}
