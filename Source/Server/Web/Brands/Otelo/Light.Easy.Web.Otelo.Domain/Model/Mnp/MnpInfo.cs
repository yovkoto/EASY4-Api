namespace Light.Easy.Web.Otelo.Domain.Model.Mnp
{
    using Automatonymous;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Otelo.Domain.Enums;
    using Newtonsoft.Json;
    using System;

    public class MnpInfo : IContainsError
    {
        public StatusSummary Status => new StatusSummary
        {
            State = this.MnpState
        };

        [JsonProperty("msisdn")]
        public string MSISDN { get; set; }

        [JsonProperty("contract_id")]
        public string ContractId { get; set; }

        [JsonProperty("mnp_state")]
        public string MnpState { get; set; }

        [JsonProperty("porting_date")]
        public string PortingDate { get; set; }

        [JsonProperty("porting_date_type")]
        public string PortingDateType { get; set; }

        public EasyException Error { get; set; }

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
