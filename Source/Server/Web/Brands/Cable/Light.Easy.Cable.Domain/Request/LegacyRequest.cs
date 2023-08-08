namespace Light.Easy.Cable.Domain.Request
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Domain.Shared.Interfaces;

    public class LegacyRequest : CableBaseRequest, IApiRequest
    {
        public LegacyRequest(string data)
        {
            this.Data = data;
        }

        public string Data { get; set; }
    }

    public class AvailabilityGetRequest : LegacyRequest, ILegacy
    {
        public AvailabilityGetRequest(string addressId)
            : base(null)
            {
            this.Url = $"availability/{addressId}";
        }
    }

    public class AvailabilityPutRequest : LegacyRequest, ILegacy, ILegacyRequest
    {
        public AvailabilityPutRequest(string addressId)
            : this(addressId, null)
        {
        }

        public AvailabilityPutRequest(string addressId, string model)
            : base(null)
        {
            this.Url = $"availability/{addressId}";
            this.Data = model;
            this.Method = System.Net.Http.HttpMethod.Put;
        }
    }

    public class AvailabilityPutModel
    {
        public string AddressId { get; set; }

        public ApiPortfolio selection { get; set; }
    }
}
