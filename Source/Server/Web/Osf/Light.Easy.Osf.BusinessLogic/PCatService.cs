namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.JsonExportModels;
    using Light.Easy.Osf.Domain.JsonExportModels.Cable;
    using Light.Easy.Osf.Domain.JsonExportModels.Fixed;
    using Light.Easy.Osf.Domain.JsonExportModels.Mobile;
    using Newtonsoft.Json;
    using Domain.PCat;
    using Light.Easy.Domain.Abstractions;

    internal class PCatService : IPCatService
    {
        private const int PrefixLength = 3;
        private readonly ICache cache;
        public const string CacheProductsKey = "PCatService.products";

        public PCatService(ICache cache)
        {
            this.cache = cache;
        }

        public async Task<CableExportCatalogResponseModel> GetCable()
            => await this.GetModel<CableExportCatalogResponseModel>(nameof(GetCable)[PrefixLength..]);

        public async Task<FixedExportCatalogResponseModel> GetFixed()
            => await this.GetModel<FixedExportCatalogResponseModel>(nameof(GetFixed)[PrefixLength..]);

        public async Task<MobileExportCatalogResponseModel> GetMobile()
            => await this.GetModel<MobileExportCatalogResponseModel>(nameof(GetMobile)[PrefixLength..]);

        public async Task<AllExportCatalogResponseModel> GetAll()
            => await this.GetModel<AllExportCatalogResponseModel>(nameof(GetAll)[PrefixLength..]);

        public async Task<Domain.PCat.Product> GetProductAsync(string sku)
        {
            await this.CheckProductsCache();
            if (await this.cache.HashExistsAsync(CacheProductsKey, sku))
            {
                return await this.cache.HashGetAsync<Domain.PCat.Product>(CacheProductsKey, sku);
            }

            return null;
        }

        public async Task CheckProductsCache()
        {
            long length = await this.cache.HashLengthAsync(CacheProductsKey);
            if (length == 0)
            {
                var dict = (await this.GetAllProducts()).ToDictionary(k => k.Sku, v => v);

                await this.cache.HashSetAsync(CacheProductsKey, dict);
            }
        }

        public async Task<IEnumerable<Domain.PCat.Product>> GetAllProducts()
        {
            var products = (await this.GetAll())
                .ExportCatalogResponse
                .Products;

            return products switch
            {
                null => throw new Exception("Products are missing"),
                _ => products
            };
        }

        private async Task<T> GetModel<T>(string type)
        {
            if (type == "All")
            {
                var pcatFileKey = $"{Easy.Domain.Common.Enums.EContainerNames.Osf}:{Easy.Domain.Common.Enums.ECashType.pcatCategory}:{Domain.Constants.OsfChannels.Retail.ToLower()}";
                var objFromCache = await this.cache.GetObjectAsync<T>(pcatFileKey);
                if (objFromCache == null)
                {
                    objFromCache = JsonConvert.DeserializeObject<T>(await File.ReadAllTextAsync($"./Data/{type}_Retail.json"));
                    await this.cache.SetObjectAsync(pcatFileKey, objFromCache);
                }
                return objFromCache;
            }
            else // for types != All
            {
                return JsonConvert.DeserializeObject<T>(await File.ReadAllTextAsync($"./Data/{type}_Retail.json"));
            }
        }
    }
}
