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
        undefined = 0,
        bookingPrint = 1,
        bookingConfirm = 2,
        login = 3,
        exception = 4,

        /// <summary>
        /// automatic cron job linked with EVA import
        /// </summary>
        addAccountFromProvis = 5,

        /// <summary>
        /// automatic cron job will add a new user linked with EVA import
        /// </summary>
        newUserAdded = 6
    }
}
