using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    public enum EHardwareContractStatus
    { CRE, ACT, TER, DIS, CAN }

    public class HardwareContract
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
