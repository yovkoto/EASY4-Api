namespace Light.Easy.Domain.Data
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Data.Base;

    public class ProductFamily : BaseEntityName<int>
    {
        public int? Sort { get; set; }

        public int VvlHardware { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}
