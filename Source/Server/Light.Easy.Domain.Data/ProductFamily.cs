namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ProductFamily", Schema = Brand.Schema)]
    public class ProductFamily : BaseEntityName<int>
    {
        public int? Sort { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}
