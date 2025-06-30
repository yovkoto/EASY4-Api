namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.SyncFixedNetGetCustomerData.CustomerInformation;
    using Newtonsoft.Json;
    using System;
    [Serializable()]
    public class BankAccount
    {
        public string IBAN { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BIC { get; set; }
        public bool isDeviatingOwner { get; set; } = false;

        public string owner { get; set; }

        public Address bankAddress { get; set; }
    }
}
