namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Product", Schema = Brand.Schema)]
    public class PropertyType : BaseEntity<int>
    {
        public int? parentId { get; set; }

        public string name { get; set; }
    }
}
