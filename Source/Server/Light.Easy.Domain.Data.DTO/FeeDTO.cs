namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Shared;
    using Newtonsoft.Json;

    public class FeeDTO
    {
        [JsonProperty("price")]
        public int Price { get; set; } //TODO why is int here???

        [JsonProperty("unit")]
        public string Unit { get; set; } = Constants.Units.CurrencyUnit;

        public FeeDTO(int value) =>
            this.Price = value;
    }
}
