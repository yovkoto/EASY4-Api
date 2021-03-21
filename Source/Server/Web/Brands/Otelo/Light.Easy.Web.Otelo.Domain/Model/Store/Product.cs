using Light.Easy.Web.Otelo.Domain.Model.Booking;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    public class Product
    {
        [JsonProperty("tariff_identifier")]
        public int tariffIdentifier { get; set; }

        public string name { get; set; }

        [JsonProperty("promo_code")]
        public string promoCode { get; set; }

        public IEnumerable<Promotion> promotions { get; set; }

        public IEnumerable<TariffOption> tariffoptions { get; set; }

        public Article article { get; set; }

        [JsonProperty("hardware_info")]
        public Hardware hardwareInfo { get; set; }

        //[JsonProperty("is)current")]
        //public bool isCurrent { get; set; }

        //[JsonProperty("available_for_contract_renewal")]
        //public bool availableForContractRenewal { get; set; }

        //[JsonProperty("requires_contract_renewal")]
        //public bool requiresContractRenewal { get; set; }
    }
}
