namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("PropertyType", Schema = Brand.Schema)]
    public class PropertyType : BaseEntity<int>
    {
        public int? ParentId { get; set; }

        public string Name { get; set; }
    }
}
