namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming
{
    using Light.Easy.Domain.Common.Enums;

    public class SRGMessage
    {
        public string CommunicationChainId { get; set; }

        public string Token { get; set; }

        public ERequestType Type { get; set; }

        public dynamic Payload { get; set; }

        public LegacyMessageProperties Legacy { get; set; }
    }
}
