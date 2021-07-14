namespace Light.Easy.Domain.Web.Middlewares
{
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class HandleUnauthMiddleware
    {
        private readonly RequestDelegate _next;

        public HandleUnauthMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);
            if (context.Response?.StatusCode == 401)
            {
                throw new EasyException(ErrorCodes.Internal.AuthorizationTokenError);
            }
        }
    }
}
