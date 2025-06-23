namespace Light.Easy.Domain.Web.Middleware
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Messaging;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Sentry;

    public static class ExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionMiddleware(this IApplicationBuilder app)
            => app.UseMiddleware<ExceptionMiddleware>();
    }

    public class ExceptionMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            this.logger = logger;
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                httpContext.User = EasyPrincipal.FromContext(httpContext);

                if (httpContext.Request.Path != "/health")
                {
                    if (SentrySdk.IsEnabled)
                    {
                        SentrySdk.CaptureMessage($"Invoke: {ContainerContext.Current.Configuration.AppKey} {httpContext.Request.Path}");
                    }

                    this.logger.LogDebug("Request (" + EasyPrincipal.ToString(httpContext.User) + ", " + httpContext.Request.Method + ": " + httpContext.Request.Headers["Origin"].FirstOrDefault() + "): " + httpContext.Request.Path);
                }

                // httpContext.Response.Headers.Add("Access-Control-Allow-Origin", httpContext.Request.Headers["Origin"].FirstOrDefault());
                // httpContext.Response.Headers.Add("Access-Control-Allow-Methods", "GET,POST,DELETE,PUT,PATCH,OPTIONS");
                // httpContext.Response.Headers.Add("Access-Control-Allow-Headers", "*"); // "Content-Type, Authorization, Origin, Accept, X-Requested-With, Content-Type, Access-Control-Request-Method, Access-Control-Request-Headers");
                // if (httpContext.Request.Method == "OPTIONS")
                // {
                //     httpContext.Response.StatusCode = (int)System.Net.HttpStatusCode.OK;
                //     return;
                // }
                await this.next(httpContext);
            }
            catch (Exception e)
            {
                if (SentrySdk.IsEnabled)
                {
                    SentrySdk.CaptureException(e);
                }

                if (httpContext.Response.HasStarted) return;

                this.logger.LogError(e, "{type} - {message}\n{stackTrace} ", e.GetType().Name, e.Message, e.StackTrace);

                var innerEx = e.InnerException;

                if (innerEx != null)
                {
                    this.logger.LogError(innerEx, $"Inner exception in Exception Middleware: {innerEx.Message}");
                }

                await this.HandleExceptionAsync(httpContext, e);
            }
        }

        private async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            // this.logger.LogError(exception, "middleware"); // not needed additonal error message logging withouth any information?
            var statusCode = 500;
            var message = string.Empty;

            string errorCode = null;

            message = exception switch
            {
                _ => "Internal Server Error from the custom middleware.",
            };

            IApiError error = null;

            if (exception is EasyException)
            {
                var ex = exception as EasyException;
                errorCode = ex.ErrorCode;
                statusCode = ex.GetStatusCodeFromException();
                error = ex.GetError();
            }
            else
            {
                error = new ApiError()
                {
                    Status = statusCode,
                    Title = "Internal Server Error from the custom middleware.",
                    Detail = new ApiErrorDetail()
                    {
                        Code = "ebe-" + StringExtensions.RandomString(),
                        Text = "Easy backend error " + exception.ToDetailedString()
                    }
                };

                this.LogInternalError(context, error, exception);
            }

#if DEBUG
            error.Detail.Text = $"{exception.Message}\n{exception.StackTrace}\n{exception.InnerException}";
#endif

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonConvert.SerializeObject(
                error)); // new { errorCode, message, debug },
        }

        private void LogInternalError(HttpContext context, IApiError error, Exception ex)
        {
            try
            {
                JournalBusRequest item = new JournalBusRequest()
                {
                    Username = context != null && context.User != null && context.User.Identity != null ? context.User.Identity.Name : "sys",
                    Type = Common.Enums.EJournalType.Exception,
                    Container = ContainerContext.Current.Configuration.AppKey,
                    Code = error.Detail.Code,
                    Text = ex.ToDetailedString(),

                    // Url = HttpContext
                };

                ContainerContext.Current.LogJournal(item);
            }
            catch
            {
            }
        }
    }
}
