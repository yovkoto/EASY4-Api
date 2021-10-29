namespace Light.Easy.Web.Otelo.Domain.Model
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;

    public class Portfolio
    {
        public EMarket Market { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PromoCode { get; set; } = null;
    }
}
