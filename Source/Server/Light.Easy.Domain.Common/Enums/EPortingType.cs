namespace Light.Easy.Domain.Common.Enums
{
    public enum EPortingType
    {
        undefined = 0,
        asap = 1,
        contractEnd = 2,
        custom = 3,
        date = 4,

        /// <summary>
        /// for cable
        /// </summary>
        AlreadyCanceled,
        HandInLater,
        NoTerm,
        EndDate
    }

    public enum EPortingNumberType
    {
        undefined = 0,
        single = 1,
        multiple = 2,
        later = 3,
        portWithNewProvider = 4
    }
}
