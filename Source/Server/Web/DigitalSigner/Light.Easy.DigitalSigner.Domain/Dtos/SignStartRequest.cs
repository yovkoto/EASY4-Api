namespace Light.Easy.DigitalSigner.Domain.Dtos
{
    public class SignStartRequest : Messages.SignStartRequestMessage
    {
        public new string Pdf { get; set; }
    }
}
