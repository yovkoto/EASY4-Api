namespace Light.Easy.DigitalSigner.Domain.Dtos
{
    public class SignStartRequest
    {
        public string OrderId { get; set; }
        public string Email { get; set; }
        public string Base64Pdf { get; set; }
    }
}
