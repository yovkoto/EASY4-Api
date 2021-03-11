namespace Light.Easy.Domain.Data
{
    using Newtonsoft.Json;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("OptionExclude", Schema = Brand.Schema)]
    public class OptionExclude
    {
        public int optionId { get; set; }

        public virtual Option option { get; set; }

        public int excludeId { get; set; }

        public virtual Option exclude { get; set; }
    }
}
