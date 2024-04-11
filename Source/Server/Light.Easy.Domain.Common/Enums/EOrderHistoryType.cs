namespace Light.Easy.Domain.Common.Enums
{
    public enum EOrderHistoryType
    {
        Undefined = 0,
        Printed = 1,
        Booked = 2,
        Archive = 3,
        PrintFailed = 4,
        BookingFailed = 5,

        /// <summary>
        /// cable - ACTIVE
        /// </summary>
        RemoteInProcess = 6,

        /// <summary>
        /// cable - ERROR
        /// </summary>
        RemoteFailed = 7,

        /// <summary>
        /// OK
        /// </summary>
        RemoteFinalized = 8,

        /// <summary>
        /// IN_MANUAL_PROCESSING
        /// </summary>
        RemoteManual = 9,

        /// <summary>
        /// For manual/auto check MNP
        /// </summary>
        StatusMnp = 10,

        /// <summary>
        /// For DSL activation checks
        /// </summary>
        Status = 11,

        /// <summary>
        /// will be issued in DS saga.
        /// </summary>
        DigitalSignInitiated = 12,

        /// <summary>
        /// will be issued in DS saga.
        /// </summary>
        DigitalSignConfirmed = 13
    }
}