namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Option", Schema = Brand.Schema)]
    public class Option : BaseEntityNameKey<int>
    {
        public string OsfKey { get; set; }

        public int BrandId { get; set; }

        public virtual Brand Brand { get; set; }

        public int Type { get; set; }

        public virtual ICollection<OptionExclude> ExcludesOptions { get; set; }

        public virtual ICollection<OptionExclude> ExcludedByOptions { get; set; }

        [NotMapped]
        public IEnumerable<string> Excludes { get; set; }
    }
}
