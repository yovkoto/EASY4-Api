namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants
{
    public enum EActivationRequestStatus
    {
        undefined = 0,
        running = 1,
        failed = 2,
        done = 4,
        invalid = 8,
        created = 16,
        corrected = 32,
        timeout = 64,
        /// <summary>
        /// used for cable if the availability delivers notAvailable
        /// </summary>
        notAvailable = 128,
        inProcess = 256,
        tempResult = 512,
        /// <summary>
        /// will be set if current status is timeot/inprocess and epos delivers error
        /// </summary>
        failedProcess = 1024,
        /// <summary>
        /// used for empty AntwortStatus objects, eg <AntwortStatus/>
        /// </summary>
        withoutStatusDetails = 2048
    }
}
