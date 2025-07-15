namespace Light.Easy.Scim.Web.ExceptionHandlers
{
    using Light.Easy.Scim.Domain.Exceptions;
    using Microsoft.AspNetCore.Diagnostics;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    public class NotFoundHandler : IExceptionHandler
    {
        private readonly ILogger<NotFoundHandler> _logger;

        public NotFoundHandler(ILogger<NotFoundHandler> logger)
        {
            _logger = logger;
        }


        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not NotFoundException notFoundException)
            {
                return false;
            }

            _logger.LogError(notFoundException, "Exception occurred: {Message}", notFoundException.Message);

            var response = new ProblemDetails
            {
                Detail = notFoundException.Message
            };

            httpContext.Response.StatusCode = StatusCodes.Status404NotFound;

            await httpContext.Response
                .WriteAsJsonAsync(response, cancellationToken);

            return true;
        }

    }
}
