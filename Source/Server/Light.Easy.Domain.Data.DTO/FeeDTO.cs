namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common;

    public class FeeDTO
    {
        public int Price { get; set; }

        public string Unit { get; set; } = Constants.Units.CurrencyUnit;

        public FeeDTO() { }

        public FeeDTO(int value) =>
            this.Price = value;
    }
}
