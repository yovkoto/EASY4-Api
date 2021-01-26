namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Shared;
    using Newtonsoft.Json;

    public class Fee
    {
        [JsonProperty("price")]
        public int Price { get; set; } //TODO why is int here???

        [JsonProperty("unit")]
        public string Unit { get; set; } = Constants.Units.CurrencyUnit;

        public Fee(int value) =>
            this.Price = value;
    }
}
