namespace Light.Easy.Ds.BusinessLogic
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Log;
    using Microsoft.Extensions.Logging;

    public static class LogExtension
    {
        public static void Error<T>(this ILogger<T> me, string message, LogContextBase context) => me.Context<T>(ELogLevel.Error, message, context);

        public static void Trace<T>(this ILogger<T> me, string message, LogContextBase context) => me.Context<T>(ELogLevel.Trace, message, context);

        public static void Information<T>(this ILogger<T> me, string message, LogContextBase context) => me.Context<T>(ELogLevel.Info, message, context);

        public static void Critical<T>(this ILogger<T> me, string message, LogContextBase context) => me.Context<T>(ELogLevel.Critical, message, context);

        public static void Debug<T>(this ILogger<T> me, string message, LogContextBase context) => me.Context<T>(ELogLevel.Debug, message, context);

        public static void Warning<T>(this ILogger<T> me, string message, LogContextBase context) => me.Context<T>(ELogLevel.Warning, message, context);

        public static void Context<T>(this ILogger<T> me, ELogLevel level, string message, LogContextBase context)
        {
            using (me.BeginScope(new Dictionary<string, object>
            {
                ["Event"] = context.Event,
                ["Group"] = context.Group
            }))
            {
                switch (level)
                {
                    case ELogLevel.Error:
                        me.LogError(message);
                        break;
                    case ELogLevel.Trace:
                        me.LogTrace(message);
                        break;
                    case ELogLevel.Info:
                        me.LogInformation(message);
                        break;
                    case ELogLevel.Warning:
                        me.LogWarning(message);
                        break;
                    case ELogLevel.Critical:
                        me.LogCritical(message);
                        break;
                    case ELogLevel.Debug:
                    default:
                        me.LogDebug(message);
                        break;
                }
            }
        }
    }
}
