using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Store.Domain
{
    [Table("StoreOptionExclude")]
    public class OptionExclude
    {
        public int optionId { get; set; }
        public virtual Option option { get; set; }

        public int excludeId { get; set; }
        public virtual Option exclude { get; set; }
    }
}
