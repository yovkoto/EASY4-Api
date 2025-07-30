namespace Light.Easy.Srg.Domain.Classes.DTO.External.Outgoing
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Newtonsoft.Json;
    using System;

    public class SRBSignalRMessage
    {
        public string SRBChainId { get; set; }

        public string Token { get; set; }

        public ERequestType Type { get; set; }

        public string ConnectionId { get; set; }

        public Guid WindowId { get; set; }

        public string Data { get; set; }

        public string Url { get; set; }

        public static SRBSignalRMessage FromIncomingMessage(
                                                                IncomingMessage incomingMessage,
                                                                string srbChainId,
                                                                Guid windowId,
                                                                string connectionId
                                                           )
        {
            var payload = incomingMessage.Payload;

            var result = new SRBSignalRMessage()
            {
                SRBChainId = srbChainId,
                Token = incomingMessage.Token,
                Type = incomingMessage.Type,
                ConnectionId = connectionId,
                WindowId = windowId,
                Url = incomingMessage.Url,
                
                Data = payload.GetType() == typeof(string)
                        ? payload.ToString()
                        : JsonConvert.SerializeObject(payload)
            };

            return result;
        }
    }
}
