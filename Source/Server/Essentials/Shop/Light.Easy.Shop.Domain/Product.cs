using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Shop.Domain
{
    public class Product : BaseEntityName<int>
    {
        public ICollection<OrderProduct> OrderProducts { get; set; }
    }
}
