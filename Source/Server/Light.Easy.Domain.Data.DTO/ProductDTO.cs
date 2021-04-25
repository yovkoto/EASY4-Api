namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Services.Mapping;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;

    [DebuggerDisplay("Product: {id} inosf {osfKey}")]
    public class ProductDTO : Base.BaseModelBooking<string>, IMapFrom<Product>, IContainsError
    {
        public string osfKey { get; set; }

        public EBusinessCase businessCases { get; set; }

        public ECreditDebitType creditDebitType { get; set; }

        public List<HardwareDTO> hardware { get; set; }

        /// <summary>
        /// used for custoemr activites
        /// </summary>
        public bool hashw { get; set; }

        /// <summary>
        /// Contains a list with hardware contracts for the customer after login
        /// </summary>
        public List<HardwareContractDTO> hardwareContracts { get; set; }

        public List<OptionDTO> options { get; set; }

        public List<PropertyDTO> properties { get; set; }

        public bool isCurrent { get; set; }

        /// <summary>
        /// in case of otelo
        /// - true if all condtions are meet, otherweise should be filled with epm products so they are not missing in the ui
        /// </summary>
        public bool bookable { get; set; }

        // can be used for mnp
        public bool mnp { get; set; }

        /// <summary>
        /// For otelo 
        /// for which activationtypes is the product bookable
        /// </summary>
        public EActivationType activationType { get; set; }

        [JsonIgnore]
        public List<string> HardwareIds
        {
            get
            {
                if (this.hardware == null)
                    return new List<string>();

                return this.hardware.Select(x => x.Id).ToList();
            }
        }

        [JsonIgnore]
        public bool IsCurrent { get; set; }

        [JsonIgnore]
        public IEnumerable<BookableConditionDTO> conditions { get; set; }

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

        [JsonIgnore]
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
        public bool includesHardware { get; set; }

        [JsonProperty(PropertyName = "requires_contract_renewal")]
        public bool requiresContractRenewal { get; set; }

        [JsonProperty(PropertyName = "transfer_fee")]
        public int? transferFee { get; set; }

        [JsonProperty(PropertyName = "realization_date")]
        public string realizationDate { get; set; }
    }
}
