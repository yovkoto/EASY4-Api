namespace Light.Easy.Domain.Common.Enums
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public enum EUserStatus
    {
        @new = 1,
        active = 2,
        inactive = 3,
        blocketPw = 4,
        //blockedInactive = 5,
        resetPassword = 6,
        blockedFraud = 7,
        firstLogin = 8,

    }
}
