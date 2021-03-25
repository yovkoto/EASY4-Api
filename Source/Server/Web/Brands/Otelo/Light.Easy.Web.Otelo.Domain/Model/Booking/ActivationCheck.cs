
namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Newtonsoft.Json;

    public class ActivationCheck : ActivationCheckRemote
    {
        public string msisdn { get; set; }
    }

    public class ActivationCheckRemote
    {
        [JsonProperty("activation_code")]
        public string code { get; set; }

        [JsonProperty("pplus_token")]
        public string token { get; set; }
    }
}
