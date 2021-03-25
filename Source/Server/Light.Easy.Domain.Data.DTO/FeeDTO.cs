namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common;
    using Newtonsoft.Json;

    public class FeeDTO
    {
        [JsonProperty("price")]
        public int Price { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; } = Constants.Units.CurrencyUnit;

        public FeeDTO(int value) =>
            this.Price = value;
    }
}
