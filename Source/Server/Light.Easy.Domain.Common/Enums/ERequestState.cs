namespace Light.Easy.Domain.Common.Enums
{
    public enum ERequestState
    {
        undefined = 0,
        running = 1,
        failed = 2,
        done = 4,
        timeout = 8,
        finalize = 16
    }

    public enum EJournalType
    {
        Undefined = 0,
        BookingPrint = 1,
        BookingConfirm = 2,
        Login = 3,
        Exception = 4,

        /// <summary>
        /// automatic cron job linked with EVA import
        /// </summary>
        AddAccountFromProvis = 5,

        /// <summary>
        /// automatic cron job will add a new user linked with EVA import
        /// </summary>
        NewUserAdded = 6
    }
}
