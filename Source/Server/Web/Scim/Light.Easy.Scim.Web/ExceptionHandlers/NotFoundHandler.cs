namespace Light.Easy.Scim.Web.ExceptionHandlers
{
    using Light.Easy.Scim.Domain.Exceptions;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using System;

    public class NotFoundHandler : HandlerBase
    {
        public NotFoundHandler(ILogger<NotFoundHandler> logger) : base(logger)
        { }

        protected override Type HandledException { get; } = typeof(NotFoundException);

        protected override int StatusCode => StatusCodes.Status404NotFound;
    }
}
