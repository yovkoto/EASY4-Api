namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming
{
    public class SRGIncomingMessage : SRGMessage
    {
        public string Token { get; set; }

        public IncomingMessageLegacyProperties Legacy { get; set; }
    }
}
