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

    internal class JsonDataService : IJsonDataService
    {
        private const int PrefixLength = 3;

        public async Task<CableExportCatalogResponseModel> GetCable()
            => await this.GetModel<CableExportCatalogResponseModel>(nameof(GetCable)[PrefixLength..]);

        public async Task<FixedExportCatalogResponseModel> GetFixed()
            => await this.GetModel<FixedExportCatalogResponseModel>(nameof(GetFixed)[PrefixLength..]);

        public async Task<MobileExportCatalogResponseModel> GetMobile()
            => await this.GetModel<MobileExportCatalogResponseModel>(nameof(GetMobile)[PrefixLength..]);

        public async Task<AllExportCatalogResponseModel> GetAll()
            => await this.GetModel<AllExportCatalogResponseModel>(nameof(GetAll)[PrefixLength..]);

        public async Task<Product> GetProduct(string sku)
            => (await this.GetAll())
                .ExportCatalogResponse
                .Products
                .FirstOrDefault(x => x.Sku == sku);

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
        {
            using var r = new StreamReader($".\\Data\\{type}_Retail.json");
            var json = await r.ReadToEndAsync();
            var model = JsonConvert.DeserializeObject<T>(json);

            return model;
        }
    }
}
