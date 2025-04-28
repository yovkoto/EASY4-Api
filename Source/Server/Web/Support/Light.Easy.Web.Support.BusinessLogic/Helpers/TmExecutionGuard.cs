namespace Light.Easy.Web.Support.BusinessLogic.Helpers
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;

    public static class TmExecutionGuard
    {
        public static void GuardedExecute(ILogger logger, Action action)
        {
            return;

            try
            {
                action();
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
