namespace Light.Easy.Domain.Shared.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Configuration;
    using MassTransit;

    // todo: (2024-01-22) sm: merge with BusExtensions.
    public static class MessagingExtensions
    {
        public static async Task<Response<TResponse>> SendMessage<T, TResponse, TRequest>(
            this IBus bus,
            T message)
            where T : class
            where TResponse : class
            where TRequest : class
        {
            var client = bus.CreateRequestClient<TRequest>();

            using var request = client.Create(new
            {
                CorrelationId = Guid.NewGuid(),
                Model = new List<T> { message }
            });

            return await request.GetResponse<TResponse>();
        }

        /// <summary>
        /// Publishes a message to a scpecific queue in the message brocker.
        /// </summary>
        /// <typeparam name="T">Type of message.</typeparam>
        /// <param name="bus"><see cref="IBus"/>.</param>
        /// <param name="endpoint">Preconfigured endpoint recipient <see cref="MessageEndpoint"/>.</param>
        /// <param name="message">Object to be sent.</param>
        /// <returns><see cref="Task"/>.</returns>
        public static async Task PublishToEndpoint<T>(
            this IBus bus,
            MessageEndpoint endpoint,
            T message)
        {
            ISendEndpoint send = await bus.GetSendEndpoint(new Uri(endpoint.Url.ToLower()));

            await send.Send(message, typeof(T));
        }

        //public static async Task<Response<IBridgeResponse>> SendMessage<T>(this IBus bus, T message)
        //{
        //    var client = bus.CreateRequestClient<IBridgeSmsRequest>();

        //    using var request = client.Create(new
        //    {
        //        CorrelationId = Guid.NewGuid(),
        //        Model = new List<T> { message }
        //    });
        //    return await request.GetResponse<IBridgeResponse>();
        //}
    }
}
