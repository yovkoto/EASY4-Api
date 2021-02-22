namespace Light.Easy.Osf.Api.Middlewares
{
    using System;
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
            try
            {
                var request = context.Request;

                StringBuilder sb = new StringBuilder();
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

                var buffer = new byte[Convert.ToInt32(request.ContentLength)];
                await request.Body.ReadAsync(buffer, 0, buffer.Length);
                string bodyAsText = Encoding.UTF8.GetString(buffer);

                sb.AppendLine($"Body: {bodyAsText}");

                this.logger.LogInformation(sb.ToString());

                await this.next(context);
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToString());
                throw;
            }
        }
    }
}
