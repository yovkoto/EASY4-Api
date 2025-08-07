namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming
{
    using Light.Easy.Srg.Domain.Classes.DTO.External;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing;

    public class SRBPushModel : SRBDTOBase
    {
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
