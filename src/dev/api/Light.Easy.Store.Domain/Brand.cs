using Light.Easy.Core.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Store.Domain
{
    [Table("StoreBrand")]
    public class Brand : BaseEntityIdIntNameKey
    {
        public ICollection<Product> products { get; set; }
        public ICollection<Option> options { get; set; }
        public ICollection<Hardware> hardware { get; set; }
        //public ICollection<ProductHardware> productsWithHardware { get; set; }
    }
}
