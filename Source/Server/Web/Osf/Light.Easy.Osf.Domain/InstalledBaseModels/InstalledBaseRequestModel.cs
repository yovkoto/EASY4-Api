namespace Light.Easy.Osf.Domain.InstalledBaseModels
{
    using Light.Easy.Osf.Domain.Common.Interfaces;

    public class InstalledBaseRequestModel : IOsfRequestModel
    {
        public string id { get; set; }

        public string originator { get; set; }

        public string correlationId { get; set; }

        public string osfCustomerId { get; set; }
    }
}
