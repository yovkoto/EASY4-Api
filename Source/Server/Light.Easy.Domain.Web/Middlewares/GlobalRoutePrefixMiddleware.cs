namespace Light.Easy.Domain.Web.Middlewares
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;

    public class GlobalRoutePrefixMiddleware
    {
        private readonly RequestDelegate next;
        private readonly string routePrefix;

        public GlobalRoutePrefixMiddleware(RequestDelegate next, string routePrefix)
        {
            this.next = next;
            this.routePrefix = routePrefix;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Request.PathBase = new PathString(this.routePrefix);
            await this.next(context);
        }
    }
}
