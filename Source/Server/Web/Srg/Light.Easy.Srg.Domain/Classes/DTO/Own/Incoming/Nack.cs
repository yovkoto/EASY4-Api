namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming
{
    using Newtonsoft.Json.Linq;

    public class Nack
    {
        public string CommunicationChainId { get; set; }
        public string Description { get; set; }
        
        public dynamic Payload { get; set; }
    }
}
