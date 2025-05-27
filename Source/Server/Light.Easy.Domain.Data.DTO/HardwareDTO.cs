namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class HardwareDTO : BaseModelBooking<string>, IMapFrom<Hardware>, IHasOsfKey
    {
        public string OsfKey { get; set; }

        public int BrandId { get; set; }

        public EBusinessCase BusinessCase { get; set; }

        public EActivationType ActivationType { get; set; }

        public List<OptionDTO> Options { get; set; } = new List<OptionDTO>();
    }

    public enum EHardwareContractStatus
    {
        CRE,
        ACT,
        TER,
        DIS,
        CAN
    }

    /// <summary>
    /// used for otelo
    /// </summary>
    public class HardwareContractDTO
    {
        public string Name { get; set; }

        public string Imei { get; set; }

        [JsonProperty("basic_fee")]
        public int? BasicFee { get; set; }

        [JsonProperty("status_key")]
        [JsonConverter(typeof(StringEnumConverter))]
        public EHardwareContractStatus StatusKey { get; set; }

        [JsonProperty("contract_start_date")]
        public string ContractStartDate { get; set; }

        [JsonProperty("termination_date")]
        public string TerminationDate { get; set; }

        [JsonIgnore]
        public DateTime? Termination
        {
            get
            {
                if (string.IsNullOrEmpty(this.TerminationDate))
                {
                    return null;
                }
                else
                {
                    DateTime d;

                    if (DateTime.TryParse(this.TerminationDate, out d))
                    {
                        return d;
                    }

                    return null;
                }
            }
        }

        [JsonIgnore]
        public DateTime? ContractStart
        {
            get
            {
                if (string.IsNullOrEmpty(this.ContractStartDate))
                {
                    return null;
                }
                else
                {
                    DateTime d;

                    if (DateTime.TryParse(this.ContractStartDate, out d))
                    {
                        return d;
                    }

                    return null;
                }
            }
        }

        [JsonIgnore]
        public DateTime ContractDate
        {
            get
            {
                return DateTime.Parse(this.ContractStartDate);
            }
        }
    }

    public class HardwareGroupedByKeyAndBrand
    {
        public string CombinedKey { get; set; }

        public HardwareDTO Hardware { get; set; }
    }
}
