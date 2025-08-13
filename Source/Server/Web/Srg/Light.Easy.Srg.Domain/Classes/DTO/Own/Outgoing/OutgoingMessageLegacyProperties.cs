namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing
{
    using Light.Easy.Domain.Common.Enums;

    public class OutgoingMessageLegacyProperties
    {
        public EEasyMode Mode { get; set; }
        public string ConnectionId { get; set; }
        public string ReceiverId { get; set; }
    }
}
