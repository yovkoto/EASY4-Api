namespace Light.Easy.Srg.Domain.Classes.DTO.Own
{
    using Light.Easy.Domain.Common.Enums;

    public class SRGMessageBase
    {
        public string CommunicationChainId { get; set; }
        public ERequestType Type { get; set; }
    }
}
