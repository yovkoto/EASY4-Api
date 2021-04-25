namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Newtonsoft.Json;

    public class Topup
    {
        [JsonProperty("single_topup_amount")]
        public int SingleTopupAmount { get; set; }

        [JsonProperty("auto_topup")]
        public AutoTopup AutoTopup { get; set; }
    }
}
