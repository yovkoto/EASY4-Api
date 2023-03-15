namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class SupportController : ControllerBase
    {
        private readonly IBus bus;
        private readonly ICache cache;
        public string key = ContainerContext.Current.Configuration.AppKey + ":" + "supportTypes";
        public SupportController(IBus bus, ICache cache)
        {
            this.bus = bus;
            this.cache = cache;
        }

        [HttpGet("alltypes")]
        public async Task<GetTypesResponse> GetAllTypes()
        {
            var data = await this.cache.GetObjectAsync<GetTypesResponse>(this.key);
            if (data == null)
            {
                var client = this.bus.CreateRequestClient<GetTypesRequest>();
                using var req = client.Create(new GetTypesRequest
                {
                });

                var response = await req.GetResponse<GetTypesResponse>();
                await this.cache.SetObjectAsync(this.key, response.Message);
                return response.Message;
            }
            else
            {
                return data;
            }
        }
    }
}
