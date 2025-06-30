namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.Collections.Generic;

    public class ProductCategory : BaseEntityName<int>
    {
        public int? Sort { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}
