using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Consent
{
    public class Consent
    {
        [JsonProperty("ad_consent")]
        public bool adConsent { get; set; }

        [JsonProperty("pass_data")]
        public bool passData { get; set; }

        [JsonProperty("contract_terms_accepted")]
        public bool contractTermsAccepted { get; set; }

        [JsonProperty("contract_terms_version")]
        public string contractTermsVersion { get; set; }
    }
}
