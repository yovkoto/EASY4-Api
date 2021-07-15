namespace Light.Easy.Domain.Web.Middlewares
{
    using Microsoft.AspNetCore.Http;
    using Serilog.Context;
    using System;
    using System.Threading.Tasks;

    public class EnrichSerilogMiddleware
    {
        private readonly RequestDelegate _next;

        public EnrichSerilogMiddleware(RequestDelegate next) => _next = next;

        public Task Invoke(HttpContext context)
        {
            LogContext.PushProperty("EnvName", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"));
            LogContext.PushProperty("Username", context.User?.Identity?.Name);
            LogContext.PushProperty("MachineName", Environment.MachineName);
            if (context.Request != null && context.Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                string val = context.Request.Headers["X-Forwarded-For"].ToString();
                LogContext.PushProperty("X-Forwarded-For", val);
            }

            return _next(context);
        }
    }
}
