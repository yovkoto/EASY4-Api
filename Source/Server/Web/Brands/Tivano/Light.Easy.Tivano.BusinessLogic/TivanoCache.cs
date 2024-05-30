namespace Light.Easy.Tivano.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cache.Redis;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Store.Web;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;

    public class TivanoCache : ICacheable
    {
        private readonly ICache cache;

        private readonly IStoreWebService storeWebService;

        private readonly ILogger logger;

        public TivanoCache(ICache cache, IStoreWebService storeWebService, ILogger logger)
        {
            this.cache = cache;
            this.storeWebService = storeWebService;
            this.logger = logger;

            this.Init().GetAwaiter().GetResult();
        }

        public string Key
        {
            get { return $"{ContainerContext.Current.Configuration.AppKey}:".GlobalClean(); }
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

            await this.Load();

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
                this._data = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);
                await this.cache.SetObjectAsync(this.Key, this._data, (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);
                return this._data;
            }
            catch (Exception e)
            {
                this.logger.LogError("Issue with tivano cache initial -> ", e.ToString());
                throw e;
            }
        }
    }
}
