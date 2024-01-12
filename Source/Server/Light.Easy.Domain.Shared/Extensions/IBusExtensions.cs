namespace Light.Easy.Domain.Shared.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MassTransit;

    public static class IBusExtensions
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
