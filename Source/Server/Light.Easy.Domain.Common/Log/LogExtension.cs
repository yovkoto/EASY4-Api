namespace Light.Easy.Domain.Common.Log
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;

    public static class LogExtension
    {
        public static void Error<T>(this ILogger<T> me, string message, object context) => me.Context<T>(ELogLevel.Error, message, context);

        public static void Trace<T>(this ILogger<T> me, string message, object context) => me.Context<T>(ELogLevel.Trace, message, context);

        public static void Information<T>(this ILogger<T> me, string message, object context) => me.Context<T>(ELogLevel.Info, message, context);

        public static void Critical<T>(this ILogger<T> me, string message, object context) => me.Context<T>(ELogLevel.Critical, message, context);

        public static void Debug<T>(this ILogger<T> me, string message, object context) => me.Context<T>(ELogLevel.Debug, message, context);

        public static void Warning<T>(this ILogger<T> me, string message, object context) => me.Context<T>(ELogLevel.Warning, message, context);

        public static void Context<T>(this ILogger<T> me, ELogLevel level, string message, object context)
        {
            var ctx = context ?? new { };

            using (me.BeginScope(ctx.ToDictionaryOfProps()))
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
