namespace Light.Easy.Web.Otelo.Domain.Model.Mnp
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.Otelo.Domain.Enums;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;

    public class MnpStatusSummary : IContainsError
    {
        private readonly List<string> finalStates = new List<string>() { "CPN", "CPL", "CAN", "400", "EIN" };

        [JsonProperty("mnp_status")]
        public EMnpState State { get; set; }

        [JsonProperty("porting_date")]
        public DateTime? PortingDate { get; set; }

        [JsonProperty("porting_date_type")]
        public string PortingDateType { get; set; }

        [JsonProperty("contract_id")]
        public string ContractId { get; set; }

        [JsonProperty("status")]
        public string Status => this.IsFinal ? Mnp.MnpStatusMap[MnpStatus.Final] : Mnp.MnpStatusMap[MnpStatus.Pending];

        [JsonProperty("is_final")]
        public bool IsFinal => this.finalStates.Contains(this.State.ToString());

        public EasyException Error { get; set; }

        public object Context { get; set; }

        public static MnpStatusSummary FromInfo(MnpInfo info)
        {
            return MappingProfile.MapperInstance.Map<MnpStatusSummary>(info);
        }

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
