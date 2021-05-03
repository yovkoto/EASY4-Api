namespace Light.Easy.Web.Otelo.Domain.Model.Validation
{
    using Newtonsoft.Json;

    public class Payment : Validation.Address
    {
        [JsonProperty("payment")]
        public Base.Payment PaymentModel { get; set; }
    }
}
