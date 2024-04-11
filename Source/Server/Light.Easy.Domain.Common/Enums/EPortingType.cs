namespace Light.Easy.Domain.Common.Enums
{
    public enum EPortingType
    {
        undefined = 0,
        asap = 1,
        contractEnd = 2,
        custom = 3, // 8,
        date = 4,

        // below for cable only

        /// <summary>
        /// Altvertrag bereits gekündigt
        /// </summary>
        AlreadyCanceled = 11,

        /// <summary>
        /// Kündigungsdatum wird nachgereicht
        /// </summary>
        HandInLater = 12,

        /// <summary>
        /// Letztmögliches Kündigungsdatum
        /// </summary>
        NoTerm = 13,

        /// <summary>
        /// Altvertrag ist kein Laufzeitvertrag
        /// </summary>
        EndDate = 14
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
