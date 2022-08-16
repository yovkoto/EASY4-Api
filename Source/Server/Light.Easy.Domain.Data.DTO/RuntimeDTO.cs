namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;

    public class RuntimeDTO
    {
        public int Value { get; set; }

        public EPeriodType Type { get; set; }

        public int Unit { get; set; }
    }
}
