namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Brand : BaseEntityNameKey<int>
    {
        public const string Schema = "epm";

        public ICollection<Product> Products { get; set; }

        public ICollection<Option> Options { get; set; }

        public ICollection<Hardware> Hardware { get; set; }

        public List<ProductHardware> ProductHardware { get; set; }

        public List<OptionMap> Maps { get; set; }

        public List<OptionExclude> Excludes { get; set; }

        public List<OptionGroup> OptionGroups { get; set; }

    }
}
