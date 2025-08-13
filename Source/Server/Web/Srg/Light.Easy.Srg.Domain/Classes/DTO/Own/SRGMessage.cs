namespace Light.Easy.Srg.Domain.Classes.DTO.Own
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;

    public class SRGMessage
    {
        public string CommunicationChainId { get; set; }
        public ERequestType Type { get; set; }

        public dynamic Payload { get; set; }
    }
}
