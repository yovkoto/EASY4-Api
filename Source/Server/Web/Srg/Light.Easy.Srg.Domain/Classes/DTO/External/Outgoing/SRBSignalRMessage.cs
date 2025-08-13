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
                                                                SRGIncomingMessage incomingMessage,
                                                                string srbChainId,
                                                                Guid windowId,
                                                                string connectionId
                                                           )
        {
            var payload = incomingMessage.Payload;

            var legacy = incomingMessage.Legacy;

            if (legacy == null)
            {
                legacy = new IncomingMessageLegacyProperties()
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

                //NOTE: Do NOT change the serializer to Newtonsoft.Json.
                //The serializer fails miserably when trying to serialize a dynamic that was
                //itself deserialized from json.
                Data = JsonConvert.SerializeObject(payload)
            };

            return result;
        }
    }
}
