namespace Light.Easy.Domain.Data
{
    public class OptionOptionGroup
    {
        public virtual OptionGroup OptionGroup { get; set; }

        public int OptionGroupId { get; set; }

        public virtual Option Option { get; set; }

        public int OptionId { get; set; }
    }
}
