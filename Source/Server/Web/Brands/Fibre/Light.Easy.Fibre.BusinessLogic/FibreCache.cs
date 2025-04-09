namespace Light.Easy.Fibre.BusinessLogic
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
            if (brandKey == BrandKeys.Tivano)
            {
                //at: ugly but no time
                brandKey = BrandKeys.Fibre;
            }
            this.brandKey = brandKey;

            Init().GetAwaiter().GetResult();
        }

        public string Key
        {
            get
            {
                var key = brandKey ?? ContainerContext.Current?.Configuration?.AppKey
                          ?? throw new InvalidOperationException("No brand key or default AppKey available.");
                return $"{key}:".GlobalClean();
            }

        }

        public BrandDTO Data
        {
            get
            {
                if (_data == null)
                {
                    Load().Wait();
                }

                return _data;
            }
        }

        private BrandDTO _data { get; set; }

        private async Task Init()
        {
            _data = await cache.GetObjectAsync<BrandDTO>(Key);

            if (_data == null)
            {
                await Load();
            }
        }

        private async Task<BrandDTO> Load()
        {
            _data = new BrandDTO();
            try
            {
                _data = storeWebService.GetBrandPortfolio(brandKey);
                await cache.SetObjectAsync(Key, _data, (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);
                return _data;
            }
            catch (Exception e)
            {
                logger.LogError(e, "Issue with tivano cache initial");
                throw;
            }
        }
    }
}
