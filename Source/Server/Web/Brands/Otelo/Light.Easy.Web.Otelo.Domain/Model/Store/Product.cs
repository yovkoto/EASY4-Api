namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class Product
    {
        [JsonProperty("tariff_identifier")]
        public int? Id { get; set; }

        [JsonProperty("base_tariff_id")]
        public string BaseTariffId { get; set; }

        public string Name { get; set; }

        public EMarket? Market { get; set; }

        public Article Article { get; set; }

        [JsonProperty("hardware_info")]
        public Hardware HardwareInfo { get; set; }

        [JsonProperty("hardware_classes")]
        public List<Hardware> Hardware { get; set; }

        [JsonProperty("availability_restrictions")]
        public AvailabilityRestrictions AvailabilityRestrictions { get; set; }

        public List<Promotion> Promotions { get; set; }

        [JsonProperty("promo_code")]
        public string PromoCode { get; set; }

        [JsonProperty("tariffoptions")]
        public List<TariffOption> Options { get; set; }

        [JsonIgnore]
        public bool CanMnp
        {
            get
            {
                if (this.AvailabilityRestrictions == null)
                {
                    return true;
                }
                else
                {
                    return this.AvailabilityRestrictions.mnp == EAvailabilityMnp.MNP;
                }
            }
        }
    }
}
