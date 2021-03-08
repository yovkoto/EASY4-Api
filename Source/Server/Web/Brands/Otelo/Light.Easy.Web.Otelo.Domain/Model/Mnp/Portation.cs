using Light.Easy.Brand.Abstractions;
using Light.Easy.Domain.Shared.Models;
using Light.Easy.Web.Otelo.Domain.Model.Base;
using Light.Easy.Web.Otelo.Domain.Model.Customer;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Mnp
{
    public enum EPortingDateType
    {
        AS_SOON_AS_POSSIBLE, CONTRACT_END
    }

    public class Portation : Base.Person, IContainsCustomer
    {
        [JsonProperty("porting_msisdn")]
        public string msisdn { get; set; }

        [JsonProperty("network_key")]
        public string network { get; set; }

        [JsonProperty("provider_key")]
        public string provider { get; set; }

        [JsonProperty("porting_date_type")]
        public EPortingDateType portingDateType { get; set; }

        public CustomerLogin login { get; set; }
    }
}
