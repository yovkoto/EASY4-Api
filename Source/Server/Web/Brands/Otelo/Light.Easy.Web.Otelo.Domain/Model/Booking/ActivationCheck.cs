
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
        public string Code { get; set; }

        [JsonProperty("pplus_token")]
        public string Token { get; set; }
    }
}
