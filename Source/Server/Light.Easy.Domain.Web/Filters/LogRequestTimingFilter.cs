namespace Light.Easy.Domain.Web.Filters
{
    using System.Diagnostics;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Log;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.Extensions.Logging;

    public class LogRequestTimingFilter : ActionFilterAttribute
    {
        public class ApiLogContext : LogContextBase
        {
            public ApiLogContext(string ev, string group)
                : base(ev, group)
            {
            }

            public string Controller { get; set; }

            public string Action { get; set; }

            public int Status { get; set; }

            public long Time { get; set; }

            public string Method { get; set; }

            public string Ip { get; set; }

            public string Url { get; set; }
        }

        private readonly ILogger<LogRequestTimingFilter> logger;

        public LogRequestTimingFilter(ILogger<LogRequestTimingFilter> logger)
        {
            this.logger = logger;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            context.HttpContext.Items["Stopwatch"] = Stopwatch.StartNew();
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            var stopwatch = context.HttpContext.Items["Stopwatch"] as Stopwatch;

            stopwatch?.Stop();

            var request = context.HttpContext.Request;
            var response = context.HttpContext.Response;

            ApiLogContext c = new ApiLogContext(Constants.LogEvents.Api, ContainerContext.Current.Configuration.AppKey)
            {
                Method = request.Method,
                Ip = context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                Controller = context.ActionDescriptor.RouteValues["controller"] ?? "unknown",
                Action = context.ActionDescriptor.RouteValues["action"] ?? "unknown",
                Status = response.StatusCode,
                Time = stopwatch?.ElapsedMilliseconds ?? -1
            };

            this.logger.LogInformation($"Ingress: {$"{request.Scheme}://{request.Host}{request.Path}{request.QueryString}"}", c);
        }
    }
}
