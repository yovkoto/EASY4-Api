namespace Light.Easy.Domain.Common.Enums
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public enum EServiceStatus
    {
        Undefined = 0,

        Active = 1,

        /// <summary>
        /// blocked by user or config.
        /// </summary>
        Blocked = 2,

        Idle = 4,

        /// <summary>
        /// no actions.
        /// </summary>
        Dead = 8,

        /// <summary>
        /// if set service can accept tasks.
        /// </summary>
        Accept = 16
    }
}
