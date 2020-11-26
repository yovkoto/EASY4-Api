using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Light.Easy.Web.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            this.logger = logger;
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            string reqId = Guid.NewGuid().ToString();
            try
            {
                this.logger.LogDebug($"Start request: {reqId}");
                await this.next(httpContext);
            }
            finally
            {
                this.logger.LogDebug($"End request: {reqId}");
            }
        }
    }
}
