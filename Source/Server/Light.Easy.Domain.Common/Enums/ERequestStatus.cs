namespace Light.Easy.Domain.Common.Enums
{
    public enum ERequestStatus
    {
        Undefined = 0,
        Running = 1,
        Failed = 2, //
        Done = 4, //
        Invalid = 8, //
        Created = 16, //
        Corrected = 32, //
        Timeout = 64, //
        /// <summary>
        /// used for cable if the availability delivers notAvailable
        /// </summary>
        NotAvailable = 128, //
        InProcess = 256, //
        TempResult = 512, //
        /// <summary>
        /// will be set if current status is timeot/inprocess and epos delivers error
        /// </summary>
        FailedProcess = 1024, //
        /// <summary>
        /// used for empty AntwortStatus objects, eg <AntwortStatus/>
        /// </summary>
        WithoutStatusDetails = 2048 //

            // missing: statusChanged, deleted
    }

    public interface IHasRequestStatus
    {
        ERequestStatus Status { get; }
    }
}
