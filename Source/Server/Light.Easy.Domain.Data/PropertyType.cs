using Light.Easy.Domain.Data.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace Light.Easy.Domain.Data
{
    [Table("PropertyType", Schema = Brand.Schema)]
    public class PropertyType : BaseEntity<int>
    {
        public int? parentId { get; set; }

        public string name { get; set; }
    }
}
