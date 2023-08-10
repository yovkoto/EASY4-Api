namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.Constants;
    using Newtonsoft.Json;
    using System;

    [Serializable]
    public class CustomerStatus
    {
        public ECustomerStatus status { get; set; }
        public DateTime statusStart { get; set; }
        public DateTime statusEnd { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public BillingAccountStatus billingAccountStatus { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public CustomerType customerType { get; set; }
    }
}
