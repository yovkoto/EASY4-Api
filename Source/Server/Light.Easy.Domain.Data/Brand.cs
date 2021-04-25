namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Brand", Schema = Brand.Schema)]
    public class Brand : BaseEntityNameKey<int>
    {
        public const string Schema = "epm";

        public ICollection<Product> Products { get; set; }

        public ICollection<Option> Options { get; set; }

        public ICollection<Hardware> Hardware { get; set; }

        [NotMapped]
        public List<ProductHardware> ProductHardware { get; set; }

        [NotMapped]
        public List<OptionMap> Maps { get; set; }

        [NotMapped]
        public List<OptionExclude> Excludes { get; set; }
    }
}
