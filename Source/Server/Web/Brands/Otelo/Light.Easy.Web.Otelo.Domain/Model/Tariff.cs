using Light.Easy.Domain.Common.Enums;
using Light.Easy.Web.Otelo.Domain.Model.Store;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Light.Easy.Web.Otelo.Domain.Model
{
    //public class TariffApi
    //{
    //    [JsonProperty("tariff_identifier")]
    //    public int id { get; set; }

    //    [JsonProperty("base_tariff_id")]
    //    public string baseTariffId { get; set; }

    //    public string name { get; set; }

    //    public EMarket market { get; set; }

    //    [JsonProperty("hardware_classes")]
    //    public List<Hardware> hardwareClasses { get; set; }

    //    [JsonProperty("availability_restrictions")]
    //    public List<AvailabilityRestrictions> availabilityRestrictions { get; set; }

    //    [JsonProperty("tariffoptions")]
    //    public List<TariffOption> options { get; set; }

    //    public bool CanMnp { 
    //        get {
    //            if (this.availabilityRestrictions == null)
    //                return true;
    //            else
    //            {
    //                return this.availabilityRestrictions.Where(x => x.mnp == EAvailabilityMnp.MNP).Count() > 0;
    //            }
    //        }
    //    }
    //}
}
