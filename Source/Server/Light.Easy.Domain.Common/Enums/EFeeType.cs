namespace Light.Easy.Domain.Common.Enums
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public enum EFeeType
    {
        undeinfed = 0,
        monthly = 2,
        activation = 1,
        onetime = 3
    }

    public enum EFeePeriod
    { 
        undefined = 0,
        day,
        month,
        year
    }
}
