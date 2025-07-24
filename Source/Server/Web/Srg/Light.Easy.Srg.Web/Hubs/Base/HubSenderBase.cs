namespace Light.Easy.Srg.Web.Hubs.Base
{

    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.Domain.Classes.DTO;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public abstract class HubSenderBase<THub> : IHubSender
        where THub : Hub
    {
        private Dictionary<string, string> WindowToConnectionIds = new Dictionary<string, string>();
        private Dictionary<string, string> ConnectionToWindowIds = new Dictionary<string, string>();
        private Dictionary<string, string> WindowIdsToTokens = new Dictionary<string, string>();

        private Dictionary<string, OutgoingMessageState> Communication = new Dictionary<string, OutgoingMessageState>();
        private List<object> Nacks = new List<object>();

        private object nacksLockObject = new object();
        private object communicationLockObject = new object();
        private object connectionLockObject = new object();

        protected readonly ILogger<HubSenderBase<THub>> logger;

        public IHubContext<THub> HubContext { get; }

        public abstract string Name { get; }

        public HubSenderBase(IHubContext<THub> hubContext, ILogger<HubSenderBase<THub>> logger)
        {
            HubContext = hubContext;
            this.logger = logger;
        }

        private void SetConnection(string windowId, string connectionId, string token)
        {
            lock (connectionLockObject)
            {
                WindowToConnectionIds[windowId] = connectionId;
                ConnectionToWindowIds[connectionId] = windowId;
                WindowIdsToTokens[windowId] = token;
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

        public void OnDisconnect(string connectionId)
        {
            this.RemoveConnection(connectionId);
        }

        public void Identify(string windowId, string connectionId, string token)
        {
            this.logger.LogInformation($"{windowId} identified itself as {connectionId}.");

            this.SetConnection(windowId, connectionId, token);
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

        public string GetToken(string windowId)
        {
            lock (connectionLockObject)
            {
                return WindowIdsToTokens[windowId];
            }
        }

        public async Task SendMessageAsync(CommunicationIdentifier commId, string clientMethodName, OutgoingMessage message)
        {
            var connectionId = this.GetConnectionId(commId.WindowId);

            await EnqueueCommunication(
                                        commId,
                                        async () => { await HubContext.Clients.Client(connectionId).SendAsync(clientMethodName, message); }
                                       );
        }

        public async Task SendMessage(CommunicationIdentifier commId, ERequestType communicationType, OutgoingMessage message)
        {
            var connectionId = this.GetConnectionId(commId.WindowId);

            await EnqueueCommunication(
                                        commId,
                                        async () => { await HubContext.Clients.Client(connectionId).SendAsync("HandleMessage", communicationType, message); }
                                      );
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
        }

        public void HandleNackFailure(CommunicationIdentifier commId, object failureInfo)
        {
            MutateCommunication(commId, () =>
            {
                var key = commId.UniqueKey;

                if (this.Communication.ContainsKey(key))
                {
                    this.Communication.Remove(key);
                }

                commId.LogError(logger, $"NACK from client, failure info received:\r\n{JsonConvert.SerializeObject(failureInfo)}");
            });

            lock (nacksLockObject)
            {
                this.Nacks.Add(failureInfo);
            }
        }

        public async Task SendMessage(string windowId, string communicationChainId, ERequestType communicationType, object payload)
        {
            var connectionId = this.GetConnectionId(windowId);

            var message = new OutgoingMessage()
            {
                CommunicationChainId = communicationChainId,
                Payload = payload
            };

            await HubContext.Clients.Client(connectionId).SendAsync("HandleMessage", communicationType, message);
        }

        public object State()
        {
            lock (nacksLockObject)
            {
                lock (connectionLockObject)
                {
                    return JsonConvert.SerializeObject(
                        new
                        {
                            Connections = this.ConnectionToWindowIds,
                            NACKS = this.Nacks
                        });
                }
            }
        }
    }
}
