namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Web.Attributes;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public enum EFlat
    {
        none,
        otelo,
        community,
        festnetz,
        otelo_festnetz,
        all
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
        IDL,
        IPL,
        CDL,
        TER,
        SUS
    }

    public class Tariff : Store.Product
    {
        [JsonProperty("base_tariff_name")]
        public string BaseTariffName { get; set; }

        [JsonProperty("basic_fee")]
        public int? BasicFee { get; set; }

        [JsonProperty("phone_flat")]
        [JsonConverter(typeof(StringEnumConverter))]
        public EFlat PhoneFlat { get; set; }

        [JsonProperty("sms_flat")]
        [JsonConverter(typeof(StringEnumConverter))]
        public EFlat SmsFlat { get; set; }

        [JsonProperty("contract_start_date")]
        public string ContractStartDate { get; set; }

        [JsonProperty("contract_period")]
        public int ContractPeriod { get; set; }

        public Base.Runtime Runtime { get; set; }

        public List<Store.Article> Articles { get; set; }

        [Easy3]
        public List<string> Availability { get; set; }

        [Easy3]
        public bool Mnp
        {
            get
            {
                if (this.AvailabilityRestrictions != null)
                {
                    return this.AvailabilityRestrictions.mnp != EAvailabilityMnp.NO_MNP;
                }

                // todo : maybe wrong check with nils!
                return true;
            }
        }

        [Easy3]
        [JsonProperty("bookable_tariffoptions")]
        public List<TariffOption> BookableTariffoptions { get; set; }
        // public Dictionary<string, TariffOption> bookableTariffoptions { get; set; }
    }

    public class BookedTariff : Tariff
    {
        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty(PropertyName = "status_key")]
        public EBookedTariffStatus Status { get; set; }

        [JsonProperty("change_tariff_flag")]
        public bool ChangeTariffFlag { get; set; }

        [JsonProperty("tariff_change_possible")]
        public bool TariffChangePossible { get; set; }

        [JsonProperty("renew_contract_flag")]
        public bool RenewContractFlag { get; set; }

        [JsonProperty("status_info")]
        public string StatusInfo { get; set; }
    }

    public class BookableTariff : Tariff
    {
        [JsonProperty(PropertyName = "is_current_tariff")]
        public bool IsCurrent { get; set; }

        [JsonProperty(PropertyName = "is_current_base_tariff")]
        public bool IsCurrentBaseTariff { get; set; }

        [JsonProperty(PropertyName = "available_for_contract_renewal")]
        public bool AvailableForContractRenewal { get; set; }

        [JsonProperty(PropertyName = "available_conditions")]
        public List<BookableConditionDTO> Conditions { get; set; }

        [JsonIgnore]
        public EBusinessCase BusinessCase { get; set; }

        [JsonIgnore]
        public bool RequiresContractRenewal
        {
            get
            {
                return this.Conditions == null ? false : this.Conditions.Where(x => x.RequiresContractRenewal).Count() > 0;

            }
        }

        [JsonIgnore]
        public bool DoesNotRequiresContractRenewal
        {
            get
            {
                return this.Conditions == null ? false : this.Conditions.Where(x => !x.RequiresContractRenewal).Count() > 0;

            }
        }

        [JsonIgnore]
        public bool IncludesHardware
        {
            get
            {
                return this.Conditions == null ? false : this.Conditions.Where(x => x.IncludesHardware).Count() > 0;

            }
        }

        public BookableConditionDTO GetConditionFor(EBusinessCase bc, bool hardware)
        {
            if (this.Conditions == null)
            {
                return null;
            }

            if (bc == EBusinessCase.vvl)
            {
                return this.Conditions.Where(x => x.RequiresContractRenewal && x.IncludesHardware == hardware).FirstOrDefault();
            }
            else
            {
                return this.Conditions.Where(x => !x.RequiresContractRenewal && x.IncludesHardware == hardware).FirstOrDefault();
            }
        }

        public void SetSimOnly()
        {
            if (this.Hardware == null)
            {
                this.Hardware = new List<Hardware>();
            }

            this.Hardware.Add( new Hardware()
            {
                HardwareClass = HardwareClasses.SIMONLY,
                HardwareClassName = HardwareClasses.SIMONLY
            });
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


            if (this.Conditions == null)
            {
                return false;
            }

            if (bc == EBusinessCase.cancel)
            {
                return false;
            }
            else if (bc == EBusinessCase.tw)
            {
                return this.Conditions.Where(x => !x.RequiresContractRenewal && x.IncludesHardware).Count() > 0;
            }
            else
            {
                return this.Conditions.Where(x => x.RequiresContractRenewal && x.IncludesHardware).Count() > 0;
            }
        }
    }

    public enum EAvailabilityMnp
    {
        undefined,
        NO_MNP,
        MNP,
        MNP_RESTRICTED_PROVIDER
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
