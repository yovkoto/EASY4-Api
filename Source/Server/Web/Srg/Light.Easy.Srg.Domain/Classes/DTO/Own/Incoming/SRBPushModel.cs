namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming
{
    using Light.Easy.Srg.Domain.Classes.DTO.External;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing;
    using System;

    public class SRBPushModel : SRBDTOBase
    {
        public Guid ConnectionId { get; set; }

        public Guid WindowId { get; set; }

        public string ReceiverId { get; set; }

        public OutgoingMessage ToOutgoingMessage()
        {
            var result = new OutgoingMessage()
            {
                CommunicationChainId = SRBChainId,
                Type = Type,
                Data = Data
            };

            return result;
        }
    }
}
