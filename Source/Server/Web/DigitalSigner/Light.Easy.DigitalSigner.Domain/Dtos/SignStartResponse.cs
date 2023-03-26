namespace Light.Easy.DigitalSigner.Domain.Dtos
{
    public class SignStartResponse
    {
        public string Ref { get; set; }
        public string ExternalOrderId { get; set; }
        public object QrCode { get; set; }

        public int Status { get; set; }
    }
}
