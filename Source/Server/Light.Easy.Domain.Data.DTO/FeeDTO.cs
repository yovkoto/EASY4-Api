namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared;
    using Newtonsoft.Json;

    public class FeeDTO
    {
        public int price { get; set; }

        public string unit { get; set; } = Constants.Units.CurrencyUnit;

        public FeeDTO() { }

        public FeeDTO(int value) =>
            this.price = value;
    }
}
