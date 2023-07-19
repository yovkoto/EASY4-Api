namespace Light.Easy.Domain.Common.Enums
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// enum for holding info for retailchannelid a column in the options table that will limit services by void
    /// </summary>
    public enum EServiceVisibilityByVoid
    {
        NoInfo = 0,
        Offline = 1,
        Online = 2,
        Both = 3,
    }
}
