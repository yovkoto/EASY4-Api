namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.IO;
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
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class SupportController : ControllerBase
    {
        private readonly IBus bus;
        private readonly ICache cache;
        public string key = ContainerContext.Current.Configuration.AppKey + ":" + "supportTypes";
        public string PortfolioBrands = ContainerContext.Current.Configuration.AppKey + ":" + "brands";

        public SupportController(IBus bus, ICache cache)
        {
            this.bus = bus;
            this.cache = cache;
        }

        [AllowAnonymous]
        [HttpGet("alltypes")]
        public async Task<GetTypesResponse> GetAllTypes()
        {
            //var data = await this.cache.GetObjectAsync<GetTypesResponse>(this.key);
            //if (data == null)
            //{
                var client = this.bus.CreateRequestClient<GetTypesRequest>();
                using var req = client.Create(new GetTypesRequest { CorrelationId = Guid.NewGuid() });

                var response = await req.GetResponse<GetTypesResponse>();
                await this.cache.SetObjectAsync(this.key, response.Message);
                return response.Message;
            //}
            //else
            //{
                //return data;
            //}
        }

        [HttpGet("brands")]
        [AllowAnonymous]
        public async Task<GetBrandsCacheResponse> GetBrandsCache()
        {
#if DEBUG
            string jsonFilePath = Path.Combine(Directory.GetCurrentDirectory(), "StaticData/apiBrands.json");

            if (System.IO.File.Exists(jsonFilePath))
            {
                string jsonContent = await System.IO.File.ReadAllTextAsync(jsonFilePath);
                GetBrandsCacheResponse savedBrandsFromJSON = JsonConvert.DeserializeObject<GetBrandsCacheResponse>(jsonContent);

                if (savedBrandsFromJSON != null)
                    return savedBrandsFromJSON;
            }
#endif

            var savedBrands = await this.cache.GetObjectAsync<GetBrandsCacheResponse>(this.PortfolioBrands);

            if (savedBrands != null)
            {
                return savedBrands;
            }

            var res = await this.cache.GetObjectAsync<EpmCacheDTO>("epm::global");

            if (res == null)
            {
                throw new EasyException(
                    System.Net.HttpStatusCode.FailedDependency,
                    Constants.ErrorCodes.Database.NotFound,
                    "No export brands json in redis");
            }

            var user = EasyPrincipal.FromContext(this.HttpContext);
            var client = this.bus.CreateRequestClient<GetBrandsCacheInitialRequest>();

            var response = await client.GetResponse<GetBrandsCacheResponse>(
                new GetBrandsCacheInitialRequest
                {
                    Brands = res.Brands,
                    Token = this.HttpContext.Request.Headers[Security.Token].ToString(),
                    VoId = user.VoId, // check if not dealer
                }, default, RequestTimeout.None);

            await this.cache.SetObjectAsync(this.PortfolioBrands, response.Message);

            return response.Message;
        }
    }
}
