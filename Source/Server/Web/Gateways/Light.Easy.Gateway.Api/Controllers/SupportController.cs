namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Gateway.Domain.Support.Messages;
    using Light.Easy.Web.EPM.BusinessLogic;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using static Light.Easy.Domain.Common.Constants;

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
                using var req = client.Create(new GetTypesRequest { });

                var response = await req.GetResponse<GetTypesResponse>();
                await this.cache.SetObjectAsync(this.key, response.Message);
                return response.Message;
            }
            else
            {
                return data;
            }
        }

        [HttpGet("brands")]
        [AllowAnonymous]
        public async Task<GetBrandsCacheResponse> GetBrandsCache()
        {
            // most probably this needs to be done with a request to epm MS where a new endpoint for fetching this so at least the cache key will be dynamic
            var res = await this.cache.GetObjectAsync<EpmCacheDTO>("epm::global");

            var user = EasyPrincipal.FromContext(this.HttpContext);

            if (res == null)
            {
                // throw different error 404 makes no sense
                throw new EasyException(
                    System.Net.HttpStatusCode.NotFound,
                    Constants.ErrorCodes.Database.NotFound,
                    "No export brands json in redis");
            }

            var client = this.bus.CreateRequestClient<GetBrandsCacheRequest>();
            using var req = client.Create(new GetBrandsCacheRequest
            {
                Brands = res.Brands,
                Token = this.HttpContext.Request.Headers[Security.Token].ToString(),
                VoId = user.VoId, // check if not dealer maybe then just return the raw api_brands from radis, e.g. sm or MBVB will not have additional brands filters
            });

            var response = await req.GetResponse<GetBrandsCacheResponse>();

            // await this.cache.SetObjectAsync(this.key, response.Message);
            return response.Message;
        }
    }
}
