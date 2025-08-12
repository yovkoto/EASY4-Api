namespace Light.Easy.Srg.Domain.Classes.DTO.External.Outgoing
{
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Newtonsoft.Json;
    using System;

    public class SRBSignalRMessage : SRBDTOBase
    {
        public string Token { get; set; }

        public string Url { get; set; }

        public static SRBSignalRMessage FromIncomingMessage(
                                                                SRGMessage incomingMessage,
                                                                string srbChainId,
                                                                Guid windowId,
                                                                string connectionId
                                                           )
        {
            var payload = incomingMessage.Payload;

            var legacy = incomingMessage.Legacy;

            if (legacy == null)
            {
                legacy = new LegacyMessageProperties()
                {
                    ConnectionId = connectionId,
                    Url = "MISSING LEGACY PROPERTIES",
                    WindowId = windowId.ToString()
                };
            }

            var result = new SRBSignalRMessage()
            {
                SRBChainId = srbChainId,
                Token = incomingMessage.Token,
                Type = incomingMessage.Type,
                ConnectionId = connectionId,
                WindowId = windowId,
                Url = legacy.Url,

                //We have to serialize the payload, as that's what E3 expects...
                Data = JsonConvert.SerializeObject(payload)
            };

            return result;
        }
    }
}
