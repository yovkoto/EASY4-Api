namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.Domain.Classes.DTO.External;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Dynamic;

    public class SRBPushModel : SRBDTOBase
    {
        public EEasyMode Mode { get; set; }
        public string ReceiverId { get; set; }

        public SRGOutgoingMessage ToOutgoingMessage()
        {
            var legacyInfo = new OutgoingMessageLegacyProperties()
            {
                ConnectionId = ConnectionId,
                ReceiverId = ReceiverId,
                Mode = Mode
            };

            var payload = new SRGOutgoingMessagePayload()
            {
                RawData = JsonConvert.DeserializeObject<ExpandoObject>(Data),
                Legacy = legacyInfo
            };

            var result = new SRGOutgoingMessage()
            {
                CommunicationChainId = SRBChainId,
                Type = Type,
                Payload = payload
            };

            return result;
        }
    }
}
