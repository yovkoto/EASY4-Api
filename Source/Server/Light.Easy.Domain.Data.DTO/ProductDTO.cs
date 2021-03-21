namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Services.Mapping;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;

    public class ProductDTO : Base.BaseModel<string>, IMapFrom<Product>
    {
        public string osfKey { get; set; }

        public EBusinessCase businessCases { get; set; }

        public List<HardwareDTO> hardware { get; set; }

        /// <summary>
        /// Contains a list with hardware contracts for the customer after login
        /// </summary>
        public IEnumerable<HardwareContractDTO> hardwareContracts { get; set; }

        public IEnumerable<OptionDTO> options { get; set; }

        public bool isCurrent { get; set; }

        [JsonIgnore]
        public bool IsCurrent { get; set; }

        [JsonIgnore]
        public IEnumerable<BookableConditionDTO> conditions { get; set; }

        [JsonIgnore]
        public bool RequiresContractRenewal {
            get {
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
