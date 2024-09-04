namespace Light.Easy.Ds.Domain.Dtos
{
    using Light.Easy.Domain.Common.Models;

    public class SignStartResponse
    {
        public string OrderId { get; set; }

        public string ExternalOrderId { get; set; }

        public string QrCode { get; set; }

        public int Status { get; set; }

        public ApiError Error { get; set; }
    }
}
