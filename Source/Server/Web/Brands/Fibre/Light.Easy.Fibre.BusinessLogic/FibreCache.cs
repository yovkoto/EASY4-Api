namespace Light.Easy.Tivano.BusinessLogic
{
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Store.Web;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.Constants;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    public class FibreCache : ICacheable
    {
        private readonly ICache cache;

        private readonly IStoreWebService storeWebService;

        private readonly ILogger logger;

        private readonly string brandKey;

        public FibreCache(ICache cache, IStoreWebService storeWebService, ILogger logger, string brandKey = null)
        {
            this.cache = cache;
            this.storeWebService = storeWebService;
            this.logger = logger;
            if(brandKey == BrandKeys.Tivano)
            {
                //at: ugly, has to be changed in near future
                brandKey = BrandKeys.Fibre;
            }
            this.brandKey = brandKey;

            this.Init().GetAwaiter().GetResult();
        }

        public string Key
        {
            get
            {
                var key = this.brandKey ?? ContainerContext.Current?.Configuration?.AppKey
                          ?? throw new InvalidOperationException("No brand key or default AppKey available.");
                return $"{key}:".GlobalClean();
            }

        }

        public BrandDTO Data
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

        private BrandDTO _data { get; set; }

        private async Task Init()
        {
            this._data = await this.cache.GetObjectAsync<BrandDTO>(this.Key);

            if (this._data == null)
            {
                await this.Load();
            }
        }

        private async Task<BrandDTO> Load()
        {
            this._data = new BrandDTO();
            try
            {
                this._data = this.storeWebService.GetBrandPortfolio(this.brandKey);
                await this.cache.SetObjectAsync(this.Key, this._data, (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);
                return this._data;
            }
            catch (Exception e)
            {
                this.logger.LogError(e, "Issue with tivano cache initial");
                throw;
            }
        }
    }
}
