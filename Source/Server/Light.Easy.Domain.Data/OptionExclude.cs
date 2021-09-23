namespace Light.Easy.Domain.Data
{
    public class OptionExclude
    {
        public int OptionId { get; set; }

        public virtual Option Option { get; set; }

        public int ExcludeId { get; set; }

        public virtual Option Exclude { get; set; }
    }
}
