namespace Light.Easy.Domain.Web.Middlewares
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.AspNetCore.Http;
    using static Light.Easy.Domain.Common.Constants;

    public class HandleUnauthMiddleware
    {
        private readonly RequestDelegate _next;

        public HandleUnauthMiddleware(RequestDelegate next) => this._next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            await this._next(context);
            if (context.Response?.StatusCode == 401)
            {
                throw new EasyException(ErrorCodes.Internal.AuthorizationTokenError);
            }
        }
    }
}
