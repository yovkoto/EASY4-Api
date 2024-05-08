namespace Light.Easy.Cable.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;

    public class BrandCache : ICacheable
    {
        private readonly IBrandApiService brandApiService;
        private readonly ICache cache;

        public BrandCache(
            IBrandApiService brandApiService,
            ICache cache)
        {
            this.brandApiService = brandApiService;

            this.cache = cache;

            this.Init().GetAwaiter().GetResult();
        }

        private CableBrandCacheDTO data { get; set; }

        public string Key
        {
            get { return $"{ContainerContext.Current.Configuration.AppKey}:".GlobalClean(); }
        }

        public CableBrandCacheDTO Data
        {
            get
            {
                if (this.data == null)
                {
                    this.Load().Wait();
                }

                return this.data;
            }
        }

        private async Task Init()
        {
            this.data = await this.cache.GetObjectAsync<CableBrandCacheDTO>(this.Key);

            if (this.data == null || this.data.ApiPortfolio == null)
            {
                await this.Load();
            }
        }

        private async Task<CableBrandCacheDTO> Load()
        {
            this.data = new CableBrandCacheDTO();

            var dummy = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = EasyPrincipal.GetSystem()
            };

            var res = await this.brandApiService
                .RunAsync<PortfolioApiResponse, ApiPortfolio>(new PortfolioRequest() { Operation = dummy });

            if (res.Ok)
            {
                this.data.ApiPortfolio = res.Data;
            }

            var mnp = await this.brandApiService
                 .RunAsync<MnpApiResponse, ApiMnpC>(new MnpRequest() { Operation = dummy });

            if (mnp.Ok)
            {
                this.data.MnpProviders = mnp.Data;
            }

            await this.cache.SetObjectAsync(this.Key, this.data, (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);

            return this.data;
        }
    }

    public class CableBrandCacheDTO : BrandCacheDTO
    {
        public ApiMnpC MnpProviders { get; set; }

        public ApiPortfolio ApiPortfolio { get; set; }
    }
}
