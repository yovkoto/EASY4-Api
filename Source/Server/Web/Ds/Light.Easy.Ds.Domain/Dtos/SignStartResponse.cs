namespace Light.Easy.Ds.Domain.Dtos
{
    public class SignStartResponse
    {
        public string OrderId { get; set; }

        public string ExternalOrderId { get; set; }

        public string QrCode { get; set; }

        public int Status { get; set; }
    }
}
