namespace Light.Easy.Domain.Messaging.Tools
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils;
    using MassTransit;
    using MassTransit.Saga;
    using Microsoft.AspNetCore.Http;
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

        public static void SetAuth(this SendContext context, string token) => context.Headers.Set(Constants.Security.Token, token);

        public static void SetAuth<T>(this SendContext context, T request)
            where T : IHasToken
        {
            context.Headers.Set(Constants.Security.Token, request.Token);
        }

        public static void SetPrincipal(this SendContext context, EasyPrincipal principal)
        {
            if (principal == null)
            {
                throw new Exception(ErrorCodes.Internal.PrincipalMissing);
            }

            context.Headers.Set(Constants.Security.Token, principal.GetToken());
        }

        /// <summary>
        /// Send a request and wait for multiple response types. (https://stackoverflow.com/questions/69463259/masstransit-multiple-response-types-and-headers).
        /// </summary>
        /// <typeparam name="TRequest">Request type</typeparam>
        /// <typeparam name="T1">First type of response expected</typeparam>
        /// <typeparam name="T2">Second type of response expected</typeparam>
        /// <param name="bus">MassTransit bus</param>
        /// <param name="request">Request to be sent</param>
        /// <param name="endpointUri">Endpoint Uri</param>
        /// <param name="timeout">Communication tineout</param>
        /// <param name="callback">Context setting callback</param>
        /// <param name="token">Cancellation token</param>
        /// <returns>One of the expected response types or timeout exception</returns>
        public static async Task<Response<T1, T2>> GetResponse<TRequest, T1, T2>(
            this IBus bus,
            TRequest request,
            Uri endpointUri,
            RequestTimeout timeout = default,
            Action<SendContext<TRequest>> callback = null,
            CancellationToken token = default)
            where TRequest : class
            where T1 : class
            where T2 : class
        {
            IRequestClient<TRequest> client = bus.CreateRequestClient<TRequest>(endpointUri, timeout);

            using RequestHandle<TRequest> handle = client.Create(request, token);

            /*
            if (callback != null)
            {
                handle.UseExecute(callback);
            }
            */

            Task<Response<T1>> result1 = handle.GetResponse<T1>(false);

            Task<Response<T2>> result2 = handle.GetResponse<T2>();

            var task = await Task.WhenAny(result1, result2)
                .ConfigureAwait(false);

            await task.ConfigureAwait(false);

            return new Response<T1, T2>(result1, result2);
        }

        // todo: (2024-01-24) sm: upgrade masstransit
        //public static async Task<TResponse> GetRepsonse<TRequest, TResponse>(
        //    this IBus bus,
        //    HttpContext http,
        //    TRequest request)
        //    where TRequest : class
        //    where TResponse : class
        //{
        //    var client = bus.CreateRequestClient<TRequest>();

        //    await client.GetResponse<TResponse>(request, x => x.UseExecute(context => context.Headers.Set("tenant-id", "some-value")));
        //}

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
