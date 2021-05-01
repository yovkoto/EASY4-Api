using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Domain.Data
{
    [Table("OsfPropertyMap", Schema = Brand.Schema)]
    public class OsfPropertyMap : BaseEntityCreatedChanged<int>
    {
        public string TargetId { get; set; }

        public int TargetTypeId { get; set; }

        public string SourceId { get; set; }

        public int SourceTypeId { get; set; }

        public int CsType { get; set; }
    }
}
