namespace Light.Easy.Domain.Web.Middlewares
{
    using Microsoft.AspNetCore.Http;
    using Serilog.Context;
    using System.Threading.Tasks;

    public class EnrichSerilogMiddleware
    {
        private readonly RequestDelegate next;

        public EnrichSerilogMiddleware(RequestDelegate next) => this.next = next;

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

            return this.next(context);
        }
    }
}
