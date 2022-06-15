namespace Light.Easy.Domain.Data
{
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OptionOptionGroup
    {
        public virtual OptionGroup OptionGroup { get; set; }
        public int OptionGroupId { get; set; }

        public virtual Option Option { get; set; }
        public int OptionId { get; set; }
    }
}
