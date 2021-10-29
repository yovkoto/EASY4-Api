namespace Light.Easy.Osf.Api.Middlewares
{
    using System;
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;

    public class OsfRequestLoggingMiddleware
    {
        private readonly ILogger logger;
        private readonly RequestDelegate next;

        public OsfRequestLoggingMiddleware(RequestDelegate next, ILogger<OsfRequestLoggingMiddleware> logger)
        {
            this.logger = logger;
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            StringBuilder sb = new StringBuilder();

            try
            {
                var request = context.Request;

                sb.AppendLine($"Begin request logging: {DateTime.Now}");
                foreach (var header in request.Headers)
                {
                    sb.AppendLine($"{header.Key}: {header.Value}");
                }

                sb.AppendLine($"Scheme: {request.Scheme}");
                sb.AppendLine($"Path: {request.Path}");
                sb.AppendLine($"Method: {request.Method}");
                sb.AppendLine($"Protocol: {request.Protocol}");
                sb.AppendLine($"Connection.RemoteIpAddress: {context.Connection.RemoteIpAddress}");
                sb.AppendLine($"ContentType: {request.ContentType}");
                sb.AppendLine($"Path: {request.Path}");

                request.EnableBuffering();

                // Leave the body open so the next middleware can read it.
                using (var reader = new StreamReader(
                    context.Request.Body,
                    encoding: Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: false,
                    leaveOpen: true))
                {
                    var body = await reader.ReadToEndAsync();
                    request.Body.Position = 0;

                    sb.AppendLine($"Body: {body}");
                }

                await this.next(context);

                sb.AppendLine($"StatusCode: {context.Response?.StatusCode}");

                string responseError = nameof(responseError);
                string validError = nameof(validError);
                string responseRequest = nameof(responseRequest);
                string responseUrlStatus = nameof(responseUrlStatus);

                sb.AppendLine($"{responseError}: { context.Response?.HttpContext?.Items?[responseError]}");
                sb.AppendLine($"{validError}: { context.Response?.HttpContext?.Items?[validError]}");
                sb.AppendLine($"{responseUrlStatus}: { context.Response?.HttpContext?.Items?[responseUrlStatus]}");
                sb.AppendLine($"{responseRequest}: { context.Response?.HttpContext?.Items?[responseRequest]}");

                if (context.Response?.StatusCode > 299)
                {
                    this.logger.LogError(sb.ToString());
                    sb.Clear();
                }
            }
            catch (Exception ex)
            {
                sb.Clear();
                this.logger.LogError(ex.ToString());
                throw;
            }
            finally
            {
                if (sb.Length > 0)
                {
                    this.logger.LogInformation(sb.ToString());
                }
            }
        }
    }
}
