using Light.Easy.Domain.Common.Enums;
using Light.Easy.Web.Otelo.Domain.Model.Booking;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    public class Product
    {
        [JsonProperty("tariff_identifier")]
        public int id { get; set; }

        [JsonProperty("base_tariff_id")]
        public string baseTariffId { get; set; }

        public string name { get; set; }

        public EMarket market { get; set; }

        public Article article { get; set; }

        [JsonProperty("hardware_info")]
        public Hardware hardwareInfo { get; set; }

        [JsonProperty("hardware_classes")]
        public List<Hardware> hardwareClasses { get; set; }

        [JsonProperty("availability_restrictions")]
        public AvailabilityRestrictions availabilityRestrictions { get; set; }

        [JsonProperty("tariffoptions")]
        public List<TariffOption> options { get; set; }

        [JsonIgnore]
        public bool CanMnp
        {
            get
            {
                if (this.availabilityRestrictions == null)
                    return true;
                else
                {
                    return this.availabilityRestrictions.mnp == EAvailabilityMnp.MNP;
                }
            }
        }
    }
}
