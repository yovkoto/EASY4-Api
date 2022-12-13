namespace Light.Easy.Web.AM.BusinessLogic.Extensions
{
    using Light.Easy.Bridge.Abstractions;
    using MassTransit;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public static class IBusExtensions
    {
        public static async Task<Response<IBridgeResponse>> SendMessage<T>(this IBus bus, T message)
        {
            var client = bus.CreateRequestClient<IBridgeSmsRequest>();

            using var request = client.Create(new
            {
                CorrelationId = Guid.NewGuid(),
                Model = new List<T> { message }
            });
            return await request.GetResponse<IBridgeResponse>();
        }
    }
}
