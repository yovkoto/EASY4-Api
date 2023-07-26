namespace Light.Easy.Web.Otelo.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Web.Otelo.Domain.Model;
    using Light.Easy.Web.Otelo.Domain.Model.Consent;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;

    public class BrandCache : ICacheable
    {
        OteloBrandCacheDTO _data { get; set; }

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

        public string Key
        {
            get { return $"{ContainerContext.Current.Configuration.AppKey}:".GlobalClean(); }
        }

        public OteloBrandCacheDTO Data
        {
            get
            {
                if (this._data == null)
                {
                    this.Load().Wait();
                }

                return this._data;
            }
        }

        async Task Init()
        {
            var data = await this.cache.GetObjectAsync<OteloBrandCacheDTO>(this.Key);

            if (data == null)
            {
                await this.Load();
            }
        }

        async Task<OteloBrandCacheDTO> Load()
        {
            this._data = new OteloBrandCacheDTO();

            var dummy = new OperationContext()
            {
                Id = Guid.NewGuid(),
                Principal = EasyPrincipal.GetSystem()
            };

            var single = await this.brandApiService
                .RunAsync<TopupSingleResponse, TopupSingleDTO>(new BrandTopupSingleRequest(dummy));

            if (single.Ok)
            {
                this._data.Topup = new TopupDTO()
                {
                    Single = single.Data
                };
            }

            var mnp = await this.brandApiService
                .RunAsync<MnpProvidersResponse, MnpProviders>(new MnpProvidersRequest(dummy));

            if (mnp.Ok)
            {
                this._data.MnpProviders = mnp.Data.ToDTO();
            }

            var con = this.brandApiService.Run<ConsentsResponse, ConsentsModel>(new ConsentsRequest(dummy));

            if (con.Ok)
            {
                this._data.Consents = con.Data;
            }

            await this.cache.SetObjectAsync(this.Key, this._data, (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);

            return this._data;
        }
    }

    public class OteloBrandCacheDTO : BrandCacheDTO
    {
        public TopupDTO Topup { get; set; }

        public MnpProviderDTO MnpProviders { get; set; }

        public ConsentsModel Consents { get; set; }
    }
}
