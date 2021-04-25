

namespace Light.Easy.Web.Otelo.Domain.Model.Store
{
    using Newtonsoft.Json;

    public class Article
    {
        [JsonProperty("article_number")]
        public string ArticleNumber { get; set; }

        [JsonProperty("hardware_class")]
        public string HardwareClass { get; set; }

        [JsonProperty("monthly_subsidy_fee")]
        public int MonthlyFee { get; set; }

        [JsonProperty("single_payment_fee")]
        public int SingleFee { get; set; }
    }

}
