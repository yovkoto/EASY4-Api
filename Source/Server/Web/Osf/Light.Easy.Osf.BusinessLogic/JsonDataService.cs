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

        static Dictionary<string, Product> _products;

        public async Task<CableExportCatalogResponseModel> GetCable()
            => await this.GetModel<CableExportCatalogResponseModel>(nameof(GetCable)[PrefixLength..]);

        public async Task<FixedExportCatalogResponseModel> GetFixed()
            => await this.GetModel<FixedExportCatalogResponseModel>(nameof(GetFixed)[PrefixLength..]);

        public async Task<MobileExportCatalogResponseModel> GetMobile()
            => await this.GetModel<MobileExportCatalogResponseModel>(nameof(GetMobile)[PrefixLength..]);

        public async Task<AllExportCatalogResponseModel> GetAll()
            => await this.GetModel<AllExportCatalogResponseModel>(nameof(GetAll)[PrefixLength..]);

        public async Task<Product> GetProduct(string sku)
            => (await this.GetMemProducts()).Where(x => x.Key == sku).Select(x => x.Value).FirstOrDefault();
            //=> (await this.GetAll())
            //               .ExportCatalogResponse
            //               .Products
            //               .FirstOrDefault(x => x.Sku == sku);

        

        public async Task<Dictionary<string, Product>> GetMemProducts()
        {
            if (_products != null)
            {
                return _products;
            }

            var data = (await this.GetAllProducts()).ToList();

            return _products = data.ToDictionary(k => k.Sku, v => v);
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
        {
            return JsonConvert.DeserializeObject<T>(await File.ReadAllTextAsync($".\\Data\\{type}_Retail.json"));
            /*
            using var stream = new FileStream($".\\Data\\{type}_Retail.json", FileMode.Open, FileAccess.Read);
            byte[] bytes = new byte[stream.Length];
            int numBytesToRead = (int)stream.Length;
            int numBytesRead = 0;
            while (numBytesToRead > 0)
            {
                int n = await stream.ReadAsync(bytes, numBytesRead, numBytesToRead);

                if (n == 0)
                {
                    break;
                }

                numBytesRead += n;
                numBytesToRead -= n;
            }

            var json = Encoding.UTF8.GetString(bytes);
            var model = JsonConvert.DeserializeObject<T>(json);
            return model;
            */
        }
    }
}
