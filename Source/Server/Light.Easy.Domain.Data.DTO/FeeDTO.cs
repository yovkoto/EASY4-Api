namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;

    public class FeeDTO
    {
        public int Price { get; set; }

        public string Unit { get; set; } = Constants.Units.CurrencyUnit;

        public EFeeType Type { get; set; }

        public FeeDTO()
        {
        }

        public static FeeDTO Create(int? value)
        {
            if (value.HasValue)
            {
                return new FeeDTO(value.Value);
            }

            return null;
        }

        public static FeeDTO Create(int? value, EFeeType type)
        {
            var f = FeeDTO.Create(value);

            if (f != null)
            {
                f.Type = type;
            }

            return f;
        }

        public FeeDTO(int value) =>
            this.Price = value;
    }
}
