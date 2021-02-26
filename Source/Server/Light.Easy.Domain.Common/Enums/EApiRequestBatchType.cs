using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Common.Enums
{
    /// <summary>
    /// represents what will happen to a batch if a single request fails
    /// </summary>
    public enum EApiRequestBatchType
    {
        breakOnError = 0,
        continueOnError = 1
    }
}
