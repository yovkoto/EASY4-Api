namespace Light.Easy.Domain.Messaging.Tools
{
    using System.Linq;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using MassTransit;

    public static class BusContextExtensions
    {
        /// <summary>
        /// Will extract the <see cref="EasyPrincipal"/> from the message headers.
        /// </summary>
        /// <typeparam name="T"><see cref="T"/>.</typeparam>
        /// <param name="context">Current bus context.</param>
        /// <returns>On success <see cref="EasyPrincipal"/> or null.</returns>
        public static EasyPrincipal GetPrinciap<T>(this ConsumeContext<T> context)
            where T : class
        {
            var t = context != null && context.Headers != null ? context.Headers.Get<string>(Constants.Security.Token) : null;

            if (t != default)
            {
                return EasyPrincipal.FromToken(t);
            }

            return null;
        }

        public static void SetPrincipal(this SendContext context, EasyPrincipal principal)
        {
            context.Headers.Set(Constants.Security.Token, principal.GetToken());
        }
    }
}
