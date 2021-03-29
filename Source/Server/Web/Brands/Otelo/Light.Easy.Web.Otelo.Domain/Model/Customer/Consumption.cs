namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;

    public class Consumption : ConsumptionDTO
    {
        [JsonProperty("sms_and_voice")]
        public new ConsumptionItem smsAndVoice { get; set; }
    }
}
