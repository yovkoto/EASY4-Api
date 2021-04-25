namespace Light.Easy.Domain.Data
{
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("OptionExclude", Schema = Brand.Schema)]
    public class OptionExclude
    {
        public int OptionId { get; set; }

        public virtual Option Option { get; set; }

        public int ExcludeId { get; set; }

        public virtual Option Exclude { get; set; }
    }
}
