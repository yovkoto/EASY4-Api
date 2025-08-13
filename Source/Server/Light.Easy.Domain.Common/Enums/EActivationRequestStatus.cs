namespace Light.Easy.Domain.Common.Enums
{
    public enum EActivationRequestStatus
    {
        Undefined = 0,

        Running = 1,

        Failed = 2,

        Done = 4,

        Invalid = 8,

        /// <summary>
        /// 2023-12-18 sm - not used
        /// </summary>
        Created = 16,

        /// <summary>
        /// used for corrected addresschecks
        /// </summary>
        Corrected = 32,

        Timeout = 64,

        /// <summary>
        /// used for cable if the availability delivers notAvailable
        /// </summary>
        NotAvailable = 128,

        InProcess = 256,

        /// <summary>
        /// used for availability temp.pushs to ui
        /// </summary>
        TempResult = 512,

        /// <summary>
        /// will be set if current status is timeot/inprocess and epos delivers error
        /// </summary>
        FailedProcess = 1024,

        /// <summary>
        /// used for empty AntwortStatus objects, eg <AntwortStatus/>
        /// </summary>
        WithoutStatusDetails = 2048,

        /// <summary>
        /// Will be used for virtual customerLogins.
        /// </summary>
        Waiting = 4096
    }
}
