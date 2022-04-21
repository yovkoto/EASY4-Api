namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class ProductCategory : BaseEntityNameKey<int>
    {
        public int? Sort { get; set; }
        public ICollection<Product> Products { get; set; }
    }
}
