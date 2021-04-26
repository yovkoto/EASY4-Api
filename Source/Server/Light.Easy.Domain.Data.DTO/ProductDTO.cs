namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Services.Mapping;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;

    [DebuggerDisplay("Product: {Id} inosf {OsfKey}")]
    public class ProductDTO : Base.BaseModelBooking<string>, IMapFrom<Product>, IContainsError
    {
        public string OsfKey { get; set; }

        public EBusinessCase BusinessCases { get; set; }

        public ECreditDebitType CreditDebitType { get; set; }

        public List<HardwareDTO> Hardware { get; set; }

        /// <summary>
        /// used for custoemr activites
        /// </summary>
        public bool Hashw { get; set; }

        /// <summary>
        /// Contains a list with hardware contracts for the customer after login
        /// </summary>
        public List<HardwareContractDTO> HardwareContracts { get; set; }

        public List<OptionDTO> Options { get; set; }

        public List<PropertyDTO> Properties { get; set; }

        /// <summary>
        /// in case of otelo
        /// - true if all condtions are meet, otherweise should be filled with epm products so they are not missing in the ui
        /// </summary>
        public bool Bookable { get; set; }

        // can be used for mnp
        public bool Mnp { get; set; }

        /// <summary>
        /// For otelo 
        /// for which activationtypes is the product bookable
        /// </summary>
        public EActivationType ActivationType { get; set; }

        [JsonIgnore]
        public List<string> HardwareIds
        {
            get
            {
                if (this.Hardware == null)
                    return new List<string>();

                return this.Hardware.Select(x => x.Id).ToList();
            }
        }

        [JsonIgnore]
        public bool IsCurrent { get; set; }

        [JsonIgnore]
        public IEnumerable<BookableConditionDTO> Conditions { get; set; }

        //[JsonIgnore]
        //public bool RequiresContractRenewal {
        //    get {
        //        return this.conditions == null ? false : this.conditions.Where(x => x.requiresContractRenewal).Count() > 0;

        //    }
        //}

        //[JsonIgnore]
        //public bool DoesNotRequiresContractRenewal
        //{
        //    get
        //    {
        //        return this.conditions == null ? false : this.conditions.Where(x => !x.requiresContractRenewal).Count() > 0;

        //    }
        //}

        //[JsonIgnore]
        //public bool IncludesHardware
        //{
        //    get
        //    {
        //        return this.conditions == null ? false : this.conditions.Where(x => x.includesHardware).Count() > 0;

        //    }
        //}

        [JsonIgnore]
        public bool TariffChangePossible { get; set; }

        //[JsonIgnore]
        public bool ChangeTariffFlag { get; set; }

        [JsonIgnore]
        public bool RenewContractFlag { get; set; }
    }

    /// <summary>
    /// used for otelo
    /// </summary>
    public class BookableConditionDTO
    {
        [JsonProperty(PropertyName = "includes_hardware")]
        public bool IncludesHardware { get; set; }

        [JsonProperty(PropertyName = "requires_contract_renewal")]
        public bool RequiresContractRenewal { get; set; }

        [JsonProperty(PropertyName = "transfer_fee")]
        public int? TransferFee { get; set; }

        [JsonProperty(PropertyName = "realization_date")]
        public string RealizationDate { get; set; }
    }
}
