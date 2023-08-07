namespace Light.Easy.Domain.Web.Middlewares
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Serilog.Context;

    public class EnrichSerilogMiddleware
    {
        private readonly RequestDelegate _next;

        public EnrichSerilogMiddleware(RequestDelegate next) => this._next = next;

        public Task Invoke(HttpContext context)
        {
            try
            {
                LogContext.PushProperty("Username", context.User?.Identity?.Name);

                if (context.Request != null && context.Request.Headers.ContainsKey("X-Forwarded-For"))
                {
                    string val = context.Request.Headers["X-Forwarded-For"].ToString();
                    LogContext.PushProperty("X-Forwarded-For", val);
                }
            }
            catch
            {
            }

            return this._next(context);
        }
    }
}
