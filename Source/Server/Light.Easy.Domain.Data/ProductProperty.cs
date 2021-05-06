namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ProductProperty", Schema = Brand.Schema)]
    public class ProductProperty : PropertyBase
    {
        public virtual PropertyType Property { get; set; }

        public virtual Product Product { get; set; }
    }

    public class PropertyBase : BaseEntity<int>
    {
        public int ProductId { get; set; }

        public int PropertyId { get; set; }

        public string Value { get; set; }
    }
}
