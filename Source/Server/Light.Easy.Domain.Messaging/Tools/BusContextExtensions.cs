namespace Light.Easy.Domain.Messaging.Tools
{
    using System;
    using System.Linq;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using MassTransit;
    using MassTransit.Saga;
    using static Light.Easy.Domain.Common.Constants;

    public static class BusContextExtensions
    {
        /// <summary>
        /// Will extract the <see cref="EasyPrincipal"/> from the message headers.
        /// </summary>
        /// <typeparam name="T"><see cref="T"/>.</typeparam>
        /// <param name="context">Current bus context.</param>
        /// <returns>On success <see cref="EasyPrincipal"/> or null.</returns>
        public static EasyPrincipal GetPrincipal<T>(this ConsumeContext<T> context)
            where T : class
        {
            if (context != null)
            {
                return BusContextExtensions.FromHeaders(context.Headers);
            }

            return null;
        }

        public static EasyPrincipal GetPrincipal<TState, TModel>(this SagaConsumeContext<TState, TModel> context)
            where TState : class, ISaga
            where TModel : class
        {
            if (context != null)
            {
                return BusContextExtensions.FromHeaders(context.Headers);
            }

            return null;
        }

        /// <summary>
        /// Will create a new <see cref="OperationContext"/> and inject the principal from the headers of <see cref="ConsumeContext"/>.
        /// </summary>
        /// <typeparam name="T"><see cref="T"/>.</typeparam>
        /// <param name="context">Current consumeContext of masstrnasit.</param>
        /// <param name="child">Initial <see cref="OperationContext"/>.</param>
        /// <param name="reaction">Desired reaction e.g. where should the response being delivbered to.</param>
        /// <param name="id">Options GUID.</param>
        /// <returns>A new <see cref="OperationContext"/>.</returns>
        public static OperationContext PrepareOperation<T>(
            this ConsumeContext<T> context,
            OperationContext child,
            OperationReaction reaction,
            Guid? id = null)
            where T : class
        {
            var o = EasyOperationService.Wrap(child, reaction, id ?? Guid.NewGuid());

            o.Principal = context.GetPrincipal();

            return o;
        }

        public static void SetPrincipal(this SendContext context, EasyPrincipal principal)
        {
            if (principal == null)
            {
                throw new Exception(ErrorCodes.Internal.PrincipalMissing);
            }

            context.Headers.Set(Constants.Security.Token, principal.GetToken());
        }

        private static EasyPrincipal FromHeaders(Headers headers)
        {
            var t = headers != null ? headers.Get<string>(Constants.Security.Token) : null;

            if (t != default)
            {
                return EasyPrincipal.FromToken(t);
            }

            return null;
        }
    }
}
