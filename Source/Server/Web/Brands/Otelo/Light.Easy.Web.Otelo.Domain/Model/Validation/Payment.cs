using Newtonsoft.Json;

namespace Light.Easy.Web.Otelo.Domain.Model.Validation
{
    public class Payment : Validation.Address
    {
        [JsonProperty("payment")]
        public Base.Payment PaymentModel { get; set; }
    }
}
