namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming
{
    using System.Collections.Generic;

    public class Nack
    {
        public string CommunicationChainId { get; set; }
        public string Description { get; set; }
        //public Dictionary<string, string> Payload { get; set; }
    }
}
