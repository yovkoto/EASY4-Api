namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming
{
    public class Nack
    {
        public string CommunicationChainId { get; set; }
        public object FailureInfo { get; set; }
    }
}
