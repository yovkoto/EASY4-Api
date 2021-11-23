namespace Light.Easy.Osf.Domain.BundleModels
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Text;
    using System.Text.Json.Serialization;

    public class BundleEligibilityRequestModel
    {
        public IEnumerable<OfferContainer> offerContainer { get; set; }
    }
    public class ServiceAddress
    {
        public string city { get; set; }
        public string postCode { get; set; }
        public string streetName { get; set; }
        public string streetNr { get; set; }
        public string streetNrSuffix { get; set; }
        public string locality { get; set; }
        public string addressId { get; set; }
    }

    public class OfferContainer
    {
        public string productLineCategory { get; set; }
        public string processContext { get; set; }
        public string tariff { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IEnumerable<string> tariffs { get; set; }
        public IEnumerable<string> cartItemSkus { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string partyId { get; set; }
        public string phoneNumber { get; set; }
        public string serviceLineId { get; set; }

        public IEnumerable<string> relationshipType { get; set; }
        public bool preferredForBundling { get; set; }
        public string contractStartDate { get; set; }
        public string existingCustomerTASI { get; set; }
        public string existingCustomerTN { get; set; }
        public ServiceAddress serviceAddress { get; set; }
    }
}
