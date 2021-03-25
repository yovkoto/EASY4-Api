using Light.Easy.Domain.Data;
using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Domain.Data
{
    [Table("PropertyType", Schema = Brand.Schema)]
    public class PropertyType : BaseEntity<int>
    {
        public int? parentId { get; set; }

        public string name { get; set; }
    }
}
