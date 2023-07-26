namespace Light.Easy.Domain.Common.Enums
{
    public enum EPortingDateType
    {
        undefined,
        AS_SOON_AS_POSSIBLE,
        CONTRACT_END
    }

    public enum EPortingNumberAmount
    {
        undefined,
        single,
        multiple,
        later,
        portWithNewProvider
    }

    public enum ECablePortationType
    {
        undefined,
        AlreadyCanceled,
        HandInLater,
        NoTerm,
        EndDate
    }
}
