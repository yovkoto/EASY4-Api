namespace Light.Easy.Osf.Domain.InstalledBaseModels
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;

    public class InstalledBaseRequestModel : ApiRequest, IApiRequest
    {
        public string Id { get; set; }

        public string Originator { get; set; }

        public string CorrelationId { get; set; }

        public string OsfCustomerId { get; set; }
    }
}
