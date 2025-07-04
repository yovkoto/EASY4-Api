namespace Light.Easy.Ds.BusinessLogic
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Log;
    using Microsoft.Extensions.Logging;

    public static class LogExtension
    {
        public static void Context<T>(this ILogger<T> me, string message, LogContextBase context)
        {
            using (me.BeginScope(new Dictionary<string, object>
            {
                ["Event"] = context.Event,
                ["Group"] = context.Group
            }))
            {
                me.LogInformation(message);
            }
        }
    }
}
