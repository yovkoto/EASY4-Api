using Light.Easy.Domain.Data;
using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Domain.Data
{
    [Table("ProductProperty", Schema = Brand.Schema)]
    public class ProductProperty : BaseEntity<int>
    {
        public int productId { get; set; }

        public int propertyId { get; set; }

        public string value { get; set; }

        public virtual ProductProperty property { get; set; }

        public virtual Product product { get; set; }
    }
}
