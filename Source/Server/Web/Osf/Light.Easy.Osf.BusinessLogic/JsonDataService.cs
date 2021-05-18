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
    using Product = Domain.JsonExportModels.Product;
    using System.Collections.Concurrent;

    internal class JsonDataService : IJsonDataService
    {
        private const int PrefixLength = 3;

        static ConcurrentDictionary<string, Product> _products = new ConcurrentDictionary<string, Product>(StringComparer.OrdinalIgnoreCase);

        public async Task<CableExportCatalogResponseModel> GetCable()
            => await this.GetModel<CableExportCatalogResponseModel>(nameof(GetCable)[PrefixLength..]);

        public async Task<FixedExportCatalogResponseModel> GetFixed()
            => await this.GetModel<FixedExportCatalogResponseModel>(nameof(GetFixed)[PrefixLength..]);

        public async Task<MobileExportCatalogResponseModel> GetMobile()
            => await this.GetModel<MobileExportCatalogResponseModel>(nameof(GetMobile)[PrefixLength..]);

        public async Task<AllExportCatalogResponseModel> GetAll()
            => await this.GetModel<AllExportCatalogResponseModel>(nameof(GetAll)[PrefixLength..]);

        public async Task<Product> GetProduct(string sku)
            => (await this.GetMemProducts())
                .Where(x => x.Key == sku)
                .FirstOrDefault().Value;

        public async Task<IDictionary<string, Product>> GetMemProducts()
        {
            if (_products != null)
            {
                return _products;
            }

            await foreach (var item in ProductsAsync())
            {
                _products.TryAdd(item.Sku, item);
            }

            return _products;

            async IAsyncEnumerable<Product> ProductsAsync()
            {
                var products = (await this.GetAllProducts()).ToArray();

                for (int i = 0; i < products.Length; i++)
                {
                    yield return products[i];
                }
            }
        }

        public async Task<IEnumerable<Product>> GetAllProducts()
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
            => JsonConvert.DeserializeObject<T>(await File.ReadAllTextAsync($".\\Data\\{type}_Retail.json"));
    }
}
