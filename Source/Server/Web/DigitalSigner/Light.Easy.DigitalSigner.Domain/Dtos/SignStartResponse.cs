namespace Light.Easy.DigitalSigner.Domain.Dtos
{
    using System;

    public class SignStartResponse
    {
        // public Guid CorrelationId { get; set; }
        public string OrderId { get; set; }
        public string ExternalOrderId { get; set; }
        public string QrCode { get; set; }
        public int Status { get; set; }
    }
}
