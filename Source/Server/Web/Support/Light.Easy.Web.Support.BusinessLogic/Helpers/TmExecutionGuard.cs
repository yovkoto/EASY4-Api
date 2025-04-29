namespace Light.Easy.Web.Support.BusinessLogic.Helpers
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;

    public static class TmExecutionGuard
    {
        public static void GuardedExecute(ILogger<TmFacade> logger, Func<Task> action)
        {
            try
            {
                action.Invoke().Wait();
            }
            catch (Exception ex)
            {
                try
                {
                    if (logger != null)
                    {
                        logger.LogError(ex, $"{nameof(TmExecutionGuard)}: Intercepted exception:");
                    }
                }
                catch
                {
                }
            }
        }
    }
}
