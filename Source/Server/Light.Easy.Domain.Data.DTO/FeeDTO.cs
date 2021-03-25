namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared;
    using Newtonsoft.Json;

    public class FeeDTO
    {
        [JsonProperty("price")]
        public int Price { get; set; } 

        [JsonProperty("unit")]
        public string Unit { get; set; } = Constants.Units.CurrencyUnit;

        public FeeDTO() { }

        public FeeDTO(int value) =>
            this.Price = value;
    }
}
