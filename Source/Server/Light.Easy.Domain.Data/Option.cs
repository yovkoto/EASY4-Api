namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("StoreOption")]
    public class Option : BaseEntityIdIntNameKey
    {
        public string osfKey { get; set; }

        [JsonProperty("brandId")]
        public int BrandId { get; set; }

        [JsonProperty("brand")]
        public virtual Brand Brand { get; set; }

        [JsonProperty("excludesOptions")]
        public virtual ICollection<OptionExclude> ExcludesOptions { get; set; }

        [JsonProperty("excludedByOptions")]
        public virtual ICollection<OptionExclude> ExcludedByOptions { get; set; }

        [NotMapped]
        public IEnumerable<string> Excludes { get; set; }
    }
}
