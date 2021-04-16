namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Attributes;
    using Light.Easy.Domain.Data.DTO;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Linq;
    using Light.Easy.Domain.Common.Enums;

    public enum EFlat
    {
        none, otelo, community, festnetz, otelo_festnetz, all
    }

    /*
     * IDL: in delivery, not yet available to the customer
     * PDL: partly delivered, not completly available to the customer
     * CDL: completely delivered, product is active for the customer
     * TER: terminated, no longer available to the customer
     * SUS: suspended, option currently in sleeping state, possibly due to lack of
     */
    public enum EBookedTariffStatus
    {
        IDL, IPL, CDL, TER, SUS
    }

    public class Tariff : Store.Product
    {
        [JsonProperty("base_tariff_name")]
        public string baseTariffName { get; set; }

        [JsonProperty("basic_fee")]
        public int basicFee { get; set; }

        [JsonProperty("phone_flat")]
        [JsonConverter(typeof(StringEnumConverter))]
        public EFlat phoneFlat { get; set; }

        [JsonProperty("sms_flat")]
        [JsonConverter(typeof(StringEnumConverter))]
        public EFlat smsFlat { get; set; }

        [JsonProperty("contract_start_date")]
        public string contractStartDate { get; set; }

        [JsonProperty("contract_period")]
        public int contractPeriod { get; set; }

        public Base.Runtime runtime { get; set; }

        public List<Store.Article> articles { get; set; }

        [Easy3]
        public List<string> availability { get; set; }

        [Easy3]
        public bool mnp {
            get {
                if (this.availabilityRestrictions != null)
                {
                    return this.availabilityRestrictions.mnp != EAvailabilityMnp.NO_MNP;
                }

                //todo : maybe wrong check with nils!
                return true;
            }
        }

        [Easy3]
        [JsonProperty("bookable_tariffoptions")]
        public List<TariffOption> bookableTariffoptions { get; set; }
        //public Dictionary<string, TariffOption> bookableTariffoptions { get; set; }
    }

    public class BookedTariff : Tariff
    {
        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty(PropertyName = "status_key")]
        public EBookedTariffStatus status { get; set; }

        [JsonProperty("change_tariff_flag")]
        public bool changeTariffFlag { get; set; }

        [JsonProperty("tariff_change_possible")]
        public bool tariffChangePossible { get; set; }

        [JsonProperty("renew_contract_flag")]
        public bool renewContractFlag { get; set; }
    }

    public class BookableTariff : Tariff
    {
        [JsonProperty(PropertyName = "is_current_tariff")]
        public bool isCurrent { get; set; }

        [JsonProperty(PropertyName = "is_current_base_tariff")]
        public bool isCurrentBaseTariff { get; set; }

        [JsonProperty(PropertyName = "available_conditions")]
        public List<BookableConditionDTO> conditions { get; set; }

        [JsonIgnore]
        public EBusinessCase businessCase { get; set; }

        [JsonIgnore]
        public bool RequiresContractRenewal
        {
            get
            {
                return this.conditions == null ? false : this.conditions.Where(x => x.requiresContractRenewal).Count() > 0;

            }
        }

        [JsonIgnore]
        public bool DoesNotRequiresContractRenewal
        {
            get
            {
                return this.conditions == null ? false : this.conditions.Where(x => !x.requiresContractRenewal).Count() > 0;

            }
        }

        [JsonIgnore]
        public bool IncludesHardware
        {
            get
            {
                return this.conditions == null ? false : this.conditions.Where(x => x.includesHardware).Count() > 0;

            }
        }

        public bool HasHardware(EBusinessCase bc)
        {
            /*
                ECVVL = 11,
                ECTW = 12,
                ECVVLTW = 13,
                ECSR = 14,

                public enum EBusinessCase {
                    undefined = 0,
                    bnt = 1,
                    vvl = 2,
                    tw = 4,
                    vvltw = 8,
                    login = 16,
                    subremove = 32
                }
             */


            if (conditions == null)
                return false;

            if (bc == EBusinessCase.cancel)
                return false;
            else if (bc == EBusinessCase.tw)
            {
                return conditions.Where(x => !x.requiresContractRenewal && x.includesHardware).Count() > 0;
            }
            else
            {
                return conditions.Where(x => x.requiresContractRenewal && x.includesHardware).Count() > 0;
            }
        }
    }

    public enum EAvailabilityMnp
    {
        undefined, NO_MNP, MNP, MNP_RESTRICTED_PROVIDER
    }

    public class AvailabilityRestrictions
    {
        /// <summary>
        /// criteria_mnp
        /// </summary>
        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty("criteria_mnp")]
        public EAvailabilityMnp mnp { get; set; }
    }
}
