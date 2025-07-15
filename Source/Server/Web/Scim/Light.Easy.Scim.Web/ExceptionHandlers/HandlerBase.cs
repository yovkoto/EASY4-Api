namespace Light.Easy.Scim.Web.ExceptionHandlers
{
    using Microsoft.AspNetCore.Diagnostics;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using System.Threading;
    using System;
    using Microsoft.AspNetCore.Mvc;

    public abstract class HandlerBase : IExceptionHandler
    {
        protected readonly ILogger<HandlerBase> _logger;

        protected abstract Type HandledException { get; }
        protected abstract int StatusCode { get; }

        protected virtual bool IgnoreException(Exception exception) => (exception.GetType() != HandledException);

        public HandlerBase(ILogger<HandlerBase> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (this.IgnoreException(exception))
            {
                return false;
            }

            _logger.LogError(exception, "Exception occurred: {Message}", exception.Message);

            var response = new ProblemDetails
            {
                Detail = exception.Message
            };

            httpContext.Response.StatusCode = StatusCode;

            await httpContext
                            .Response
                            .WriteAsJsonAsync(response, cancellationToken);

            return true;
        }
    }
}
