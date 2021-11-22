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
        public IEnumerable<OfferContainerRequest> offerContainer { get; set; }//
    }
    public class OfferContainerRequest
    {
        public string productLineCategory { get; set; }

        public string processContext { get; set; }

        public string tariff { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<string> tariffs { get; set; }

        public IEnumerable<string> possibleTariffs { get; set; }

        public IEnumerable<string> cartItemSkus { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string partyId { get; set; }

        public string phoneNumber { get; set; }

        public string serviceLineId { get; set; }

        public IEnumerable<string> relationshipType { get; set; }

        public bool preferredForBundling { get; set; }

        public string contractStartDate { get; set; }

        public dynamic serviceAddress { get; set; }

        public string city { get; set; }

        public string country { get; set; }

        public string postCode { get; set; }

        public string streetName { get; set; }

        public string streetNr { get; set; }

        public string streetNrSuffix { get; set; }

        public string locality { get; set; }

        public string addressId { get; set; }

        public string existingCustomerTASI { get; set; }

        public string existingCustomerTN { get; set; }

    }

    public class BundleEligibilityAddress
    {
        public string city { get; set; }

        public string postCode { get; set; }

        public string streetName { get; set; }

        public string streetNr { get; set; }

        public string streetNrSuffix { get; set; }

        public string locality { get; set; }

        public string addressId { get; set; }
    }
}
