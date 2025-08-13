namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming
{
    using System.Dynamic;

    public class Nack
    {
        public string CommunicationChainId { get; set; }
        public string Description { get; set; }
        public ExpandoObject Payload { get; set; }
    }
}
