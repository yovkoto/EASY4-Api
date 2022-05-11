namespace Light.Easy.Domain.Data
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OptionGroupOption
    {
        public virtual OptionGroup OptionGroup { get; set; }
        public int OptionGroupId { get; set; }

        public virtual Option Option { get; set; }
        public int OptionId { get; set; }
    }
}
