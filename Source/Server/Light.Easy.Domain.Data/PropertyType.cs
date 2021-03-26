namespace Light.Easy.Domain.Data
{
<<<<<<< HEAD
    [Table("PropertyType", Schema = Brand.Schema)]
=======
    using Light.Easy.Domain.Data.Base;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Product", Schema = Brand.Schema)]
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6
    public class PropertyType : BaseEntity<int>
    {
        public int? parentId { get; set; }

        public string name { get; set; }
    }
}
