namespace Light.Easy.Osf.Domain.CustomerSearchModels
{

    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System.Runtime.Serialization;


    public class CustomerLegacyCableRequestModel : IOsfRequestModel
    {
        public string id { get; set; }

        public string correlationId { get; set; }

        public string originator { get; set; }

        public string deviceId { get; set; }
    }
}
