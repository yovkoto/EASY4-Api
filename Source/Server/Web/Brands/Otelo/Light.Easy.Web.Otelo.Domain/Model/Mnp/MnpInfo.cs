namespace Light.Easy.Web.Otelo.Domain.Model.Mnp
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using Newtonsoft.Json;
    using System;

    public class MnpInfo : IContainsError
    {
        [JsonProperty("porting_msisdn")]
        public string Msisdn { get; set; }

        [JsonProperty("contract_id")]
        public string ContractId { get; set; }

        [JsonProperty("mnp_status")]
        public string State { get; set; }

        [JsonProperty("porting_date")]
        public DateTime? PortingDate { get; set; }

        [JsonProperty("porting_date_type")]
        public string PortingDateType { get; set; }

        [JsonProperty("porting_incident")]
        public string PortingIncident { get; set; }

        public EasyException Error { get; private set; }

        public object Context { get; set; }

        public void AppendError(EasyException error)
        {
            if (this is IContainsError)
            {
                this.Error = error;
            }
            else
            {
                throw new ArgumentException("Object should implement " + typeof(IContainsError).ToString());
            }
        }
    }
}
