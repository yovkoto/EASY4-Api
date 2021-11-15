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
    using System.Collections.Concurrent;
    using Light.Easy.Domain.Abstractions;

    internal class PCatService : IPCatService
    {
        private const int PrefixLength = 3;
        private readonly ICache cache;
        ConcurrentDictionary<string, Domain.PCat.Product> _products = new ConcurrentDictionary<string, Domain.PCat.Product>(StringComparer.OrdinalIgnoreCase);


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
            => (await this.GetMemProducts())
                .Where(x => x.Key == sku)
                .FirstOrDefault().Value;

        public async Task<IDictionary<string, Domain.PCat.Product>> GetMemProducts()
        {
            if (_products != null && _products.Count > 0)
            {
                return _products;
            }

            await foreach (var item in ProductsAsync())
            {
                _ = _products.TryAdd(item.Sku, item);
            }

            return _products;

            async IAsyncEnumerable<Domain.PCat.Product> ProductsAsync()
            {
                var products = (await this.GetAllProducts()).ToArray();

                for (int i = 0; i < products.Length; i++)
                {
                    yield return products[i];
                }
            }
        }

        public async Task<IEnumerable<Domain.PCat.Product>> GetAllProducts()
        {
            var products = (await this.GetAll())
                .ExportCatalogResponse
                .Products
                .ToList();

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
