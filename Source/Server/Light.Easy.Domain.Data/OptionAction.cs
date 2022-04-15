namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OptionAction : BaseEntityChanged
    {
        public int OptionId { get; set; }

        public virtual Option Option { get; set; }

        public int TargetId { get; set; }

        public virtual Option Target { get; set; }

        public int ActionId { get; set; }
    }
}
