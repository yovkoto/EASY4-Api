namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Data.DTO;
    using Newtonsoft.Json;

    public class Consumption : ConsumptionDTO
    {
        [JsonProperty("sms_and_voice")]
        public new ConsumptionItem SmsAndVoice { get; set; }
    }
}
