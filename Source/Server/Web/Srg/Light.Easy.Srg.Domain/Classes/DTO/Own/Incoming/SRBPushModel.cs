namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing;
    using System;

    public class SRBPushModel
    {
        public string SRBChainId { get; set; }

        public Guid ConnectionId { get; set; }

        public Guid WindowId { get; set; }

        public string ReceiverId { get; set; }

        public ERequestType Type { get; set; }

        public string Data { get; set; }

        public string Token { get; set; }

        public OutgoingMessage ToOutgoingMessage()
        {
            var result = new OutgoingMessage()
            {
                CommunicationChainId = SRBChainId,
                Token = Token,
                Payload = Data
            };

            return result;
        }
    }
}
