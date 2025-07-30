namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming
{
    using Light.Easy.Domain.Common.Enums;

    public class IncomingMessage
    {
        public string CommunicationChainId { get; set; }

        public string Token { get; set; }

        public ERequestType Type { get; set; }

        public string Url { get; set; }

        public string Payload { get; set; }
    }
}
