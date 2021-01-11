using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;

namespace Light.Easy.Web.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate next;
        //private readonly AppConfig config;
        private readonly ILogger logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            this.logger = logger;
            this.next = next;
            //this.config = config;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await this.next(httpContext);
            }
            catch (Exception e)
            {
                this.logger.LogError(e, "{type} - {message}\n{stackTrace} ", e.GetType().Name, e.Message, e.StackTrace);
                await this.HandleExceptionAsync(httpContext, e);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            this.logger.LogError(exception, "middleware");

            if (string.Equals(context.Request.RouteValues["controller"]?.ToString(), "confirm", StringComparison.OrdinalIgnoreCase))
            {
                // prepare error redirect
                // context.Response.Redirect(this.config.Cors.Origin + "/lp/events?error=10");
            }
            else
            {
                var statusCode = 500;
                var message = string.Empty;
                string debug = null;
                switch (exception)
                {
                    default:
                        message = "Internal Server Error from the custom middleware.";
                        break;
                }

#if DEBUG
                debug = $"{exception.Message}\n{exception.StackTrace}\n{exception.InnerException}";
#endif
                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(
                    new { message, debug },
                    new JsonSerializerOptions { IgnoreNullValues = true }));
            }
        }
    }

    public static class ExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionMiddleware(this IApplicationBuilder app)
            => app.UseMiddleware<ExceptionMiddleware>();
    }
}
