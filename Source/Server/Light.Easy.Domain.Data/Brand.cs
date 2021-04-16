namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Brand", Schema = Brand.Schema)]
    public class Brand : BaseEntityNameKey<int>
    {
        public const string Schema = "epm";

        public ICollection<Product> products { get; set; }

        public ICollection<Option> options { get; set; }

        public ICollection<Hardware> hardware { get; set; }

        [NotMapped]
        public List<ProductHardware> productHardware { get; set; }

        [NotMapped]
        public List<OptionMap> maps { get; set; }

        [NotMapped]
        public List<OptionExclude> excludes { get; set; }
    }
}
