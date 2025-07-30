namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing
{
    using Light.Easy.Domain.Common.Enums;

    public class OutgoingMessage
    {
        public string CommunicationChainId { get; set; }
        public ERequestType Type { get; set; }
        public string Data { get; set; }
    }
}
