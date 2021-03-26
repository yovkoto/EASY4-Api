namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common;
    using Newtonsoft.Json;

    public class FeeDTO
    {
<<<<<<< HEAD
        public int price { get; set; }
=======
        [JsonProperty("price")]
        public int Price { get; set; }
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6

        public string unit { get; set; } = Constants.Units.CurrencyUnit;

        public FeeDTO() { }

        public FeeDTO(int value) =>
            this.price = value;
    }
}
