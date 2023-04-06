namespace Light.Easy.Domain.Common.Enums
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public enum EQueryOperator
    {
        undefined = 0,
        equal = 1,
        notequal = 2,
        like = 4,
        greaterThen = 8,
        lowerThen = 16
    }
}
