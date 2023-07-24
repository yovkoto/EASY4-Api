namespace Light.Easy.Domain.Common.Interfaces
{
    using Light.Easy.Domain.Common.Enums;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IDirty
    {
        EDirty Dirty { get; set; }

        bool IsNew { get; }

        object GetId();
    }
}
