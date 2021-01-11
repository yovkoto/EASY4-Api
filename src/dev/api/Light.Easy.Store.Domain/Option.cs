using Light.Easy.Core.Domain;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Store.Domain
{
    [Table("StoreOption")]
    public class Option : BaseEntityIdIntNameKey
    {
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
