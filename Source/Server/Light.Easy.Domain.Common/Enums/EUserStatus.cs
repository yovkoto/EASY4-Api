namespace Light.Easy.Domain.Common.Enums
{
    public enum EUserStatus
    {
        undefined = 0,
        @new = 1,
        active = 2,
        inactive = 3,
        blockedPw = 4,
        blockedManual = 5,
        resetPassword = 6,
        blockedFraud = 7,
        passwordExpired = 8,
        existingCustomer = 9,
        leadmsisdntan = 10,
    }

    public enum EUserPosition
    {
        undefined = 0,

        na = 7
    }

    public enum EUserGroupType
    {
        Broadcast = 3
    }
}
