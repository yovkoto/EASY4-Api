using Light.Easy.Core.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Store.Domain
{
    [Table("StoreOption")]
    public class Option : BaseEntityIdIntNameKey
    {
        public int brandId { get; set; }
        public virtual Brand brand { get; set; }
        public virtual ICollection<OptionExclude> excludesOptions { get; set; }
        public virtual ICollection<OptionExclude> excludedByOptions { get; set; }

        [NotMapped]
        public IEnumerable<string> excludes { get; set; }
    }
}
