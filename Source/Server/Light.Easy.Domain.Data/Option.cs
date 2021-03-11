namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Option", Schema = Brand.Schema)]
    public class Option : BaseEntityNameKey<int>
    {
        public string osfKey { get; set; }

        public int brandId { get; set; }

        public virtual Brand brand { get; set; }

        public virtual ICollection<OptionExclude> excludesOptions { get; set; }

        public virtual ICollection<OptionExclude> excludedByOptions { get; set; }

        [NotMapped]
        public IEnumerable<string> excludes { get; set; }
    }
}
