namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using Newtonsoft.Json.Converters;
    using System;

    public class HardwareDTO : BaseModelBooking<string>, IMapFrom<Hardware>
    {
        public string osfKey { get; set; }

        public EBusinessCase businessCase { get; set; }

        public EActivationType activationType { get; set; }

        public List<OptionDTO> options { get; set; } = new List<OptionDTO>();
    }

    public enum EHardwareContractStatus
    { CRE, ACT, TER, DIS, CAN }

    /// <summary>
    /// used for otelo
    /// </summary>
    public class HardwareContractDTO
    {
        public string name { get; set; }

        public string imei { get; set; }

        public int? basicFee { get; set; }

        [JsonProperty("status_key")]
        [JsonConverter(typeof(StringEnumConverter))]
        public EHardwareContractStatus statusKey { get; set; }

        [JsonProperty("contract_start_date")]
        public string contractStartDate { get; set; }

        [JsonProperty("termination_date")]
        public string terminationDate { get; set; }

        [JsonIgnore]
        public DateTime? Termination
        {
            get
            {
                if (string.IsNullOrEmpty(terminationDate))
                {
                    return null;
                }
                else
                {
                    DateTime d;

                    if (DateTime.TryParse(terminationDate, out d))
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
                if (string.IsNullOrEmpty(contractStartDate))
                {
                    return null;
                }
                else
                {
                    DateTime d;

                    if (DateTime.TryParse(contractStartDate, out d))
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
                return DateTime.Parse(contractStartDate);
            }
        }
    }
}
