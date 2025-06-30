namespace Light.Easy.Domain.Web.Middlewares
{
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.AspNetCore.Http;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class HandleUnauthMiddleware
    {
        private readonly RequestDelegate next;

        public HandleUnauthMiddleware(RequestDelegate next) => this.next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            await this.next(context);
            if (context.Response?.StatusCode == 401)
            {
                throw new EasyException(ErrorCodes.Internal.AuthorizationTokenError);
            }
        }
    }
}
