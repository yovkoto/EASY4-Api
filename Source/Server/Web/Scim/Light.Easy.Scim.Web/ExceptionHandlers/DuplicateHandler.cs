namespace Light.Easy.Scim.Web.ExceptionHandlers
{
    using Light.Easy.Scim.Domain.Exceptions;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using System;

    public class DuplicateHandler : HandlerBase
    {
        public DuplicateHandler(ILogger<DuplicateHandler> logger) : base(logger)
        { }

        protected override Type HandledException { get; } = typeof(DuplicateException);

        protected override int StatusCode => StatusCodes.Status409Conflict;
    }
}
