namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing
{
    public class OutgoingMessage
    {
        public string CommunicationChainId { get; set; }
        public string Token { get; set; }
        public object Payload { get; set; }
    }
}
