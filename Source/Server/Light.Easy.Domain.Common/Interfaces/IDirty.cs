namespace Light.Easy.Domain.Common.Interfaces
{
    using Light.Easy.Domain.Common.Enums;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IDirty
    {
        public EDirty Dirty { get; set; }
    }
}
