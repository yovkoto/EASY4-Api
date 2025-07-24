namespace Light.Easy.Srg.Domain.Classes.DTO.External.Outgoing
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Newtonsoft.Json;
    using System;

    public class SRBSignalRMessage
    {
        public string SRBChainId { get; set; }

        public ERequestType Type { get; set; }

        public string ConnectionId { get; set; }

        public Guid WindowId { get; set; }

        public string Data { get; set; }

        public string Url { get; set; }

        public static SRBSignalRMessage FromIncomingMessage(
                                                                IncomingMessage incommingMessage,
                                                                string srbChainId,
                                                                Guid windowId,
                                                                string connectionId
                                                           )
        {
            var payload = incommingMessage.Payload;

            var result = new SRBSignalRMessage()
            {
                SRBChainId = srbChainId,
                Type = incommingMessage.Type,
                ConnectionId = connectionId,
                WindowId = windowId,
                Data = payload.GetType() == typeof(string)
                        ? payload.ToString()
                        : JsonConvert.SerializeObject(payload)
            };

            return result;
        }
    }
}
