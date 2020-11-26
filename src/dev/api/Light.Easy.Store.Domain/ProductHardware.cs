using Light.Easy.Core.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Store.Domain
{
    [Table("StoreProductHardware")]
    public class ProductHardware : BaseEntity<int>
    {
        public int productId { get; set; }

        public virtual Product product { get; set; }

        public int hardwareId { get; set; }

        public virtual Hardware hardware { get; set; }

        public ICollection<OptionMap> optionMaps { get; set; }
    }
}
