namespace Light.Easy.Osf.BusinessLogic
{
    using System.IO;
    using System.Linq;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.JsonExportModels.Cable;
    using Light.Easy.Osf.Domain.JsonExportModels.Fixed;
    using Light.Easy.Osf.Domain.JsonExportModels.Mobile;
    using Newtonsoft.Json;
    using Domain.PCat;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;

    internal class PCatService : IPCatService
    {
        private const int PrefixLength = 3;
        private readonly ICache cache;
        public static readonly string CacheProductsKey = $"{ContainerContext.Current.Configuration.AppKey}:pcat:products";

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

            sku = sku.ApplyVirtual();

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
                var dict = (await this.GetAll()).ExportCatalogResponse.Products.ToDictionary(k => k.Sku, v => v);

                await this.cache.HashSetAsync(CacheProductsKey, dict);
            }
        }

        public async Task<IEnumerable<Domain.PCat.Product>> GetAllProducts()
        {
            await this.CheckProductsCache();
            var all = await this.cache.HashGetAllAsync<Domain.PCat.Product>(CacheProductsKey);
            return all.Values;
        }

        private async Task<T> GetModel<T>(string type)
        {
            if (type == "All")
            {
                var pcatFileKey = $"{Easy.Domain.Common.Enums.EContainerNames.osf}:{Easy.Domain.Common.Enums.ECashType.pcatCategory}:{Domain.Constants.OsfChannels.Retail.ToLower()}";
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

    public static class PCatExtension
    {
        public static string ApplyVirtual(this string value) {
            string temp = value;
            // 2021-12-07 sm logic for virtual services
            if (temp != null && temp.IndexOf("!") > 0)
            {
                temp = temp.Substring(0, temp.IndexOf("!"));
            }

            return temp;
        }
    }
}
