namespace Light.Easy.Web.Support.BusinessLogic.Helpers
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Threading.Tasks;
    using Light.Easy.Web.Support.Domain.Config;
    using Microsoft.Extensions.Logging;

    public static class TmExecutionGuard
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void GuardedExecute(ILogger<TmFacade> logger, Func<Task> action)
        {
            try
            {
                if (ConfigHelper.BypassKTM)
                {
                    return;
                }

                if (action == null)
                {
                    if (logger != null)
                    {
                        logger.LogError($"GuardedExecute called with a NULL action, call stack:\r\n {Environment.StackTrace}");
                    }

                    return;
                }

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
