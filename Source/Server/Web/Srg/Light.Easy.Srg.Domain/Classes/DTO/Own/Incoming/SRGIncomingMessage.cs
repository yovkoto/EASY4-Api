namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming
{
    public class SRGIncomingMessage : SRGMessageBase
    {
        public string Token { get; set; }

        public IncomingMessageLegacyProperties Legacy { get; set; }

        public object Payload { get; set; }
    }
}
