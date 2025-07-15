namespace Light.Easy.Scim.Web.ExceptionHandlers
{
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using System;

    public class GenericHandler : HandlerBase
    {
        public GenericHandler(ILogger<GenericHandler> logger) : base(logger)
        { }

        protected override Type HandledException { get; } = typeof(Exception);

        protected override int StatusCode => StatusCodes.Status500InternalServerError;

        //Handle everything.
        protected override bool IgnoreException(Exception exception) => false;
    }
}
