namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming.Errors
{
    public class Nack : UIErrorMessageBase
    {
        public string CommunicationChainId { get; set; }
    }
}
