namespace Light.Easy.Domain.Common.Enums
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    // 2022-06-14 sm easy3 = ESubOptions
    public enum EHardwareOptions
    {
        Undefined = 0,
        KeyNecessery = 1,
        KeyNotNecessery = 2,
        ImeiRequired = 4,
        ImeiOptional = 8
    }
}
