namespace Light.Easy.EPM.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.DataAccess;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.EPM.Domain.Filter;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using MongoDB.Driver;
    using static Light.Easy.Domain.Common.Constants;

    public class ProductService : IProductService
    {
        private readonly IProductRepository mainRepository;
        private readonly IConfiguration configuration;
        private readonly EpmDbContext dbContext;

        public ProductService(
            EpmDbContext dbContext,
            IProductRepository mainRepository,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository ?? throw new ArgumentNullException(nameof(mainRepository));
            this.configuration = configuration;
        }

        public async Task<Product> Add(Product entity)
        {
            return await this.mainRepository.Add(entity);
        }

        public async Task<IEnumerable<Product>> AddRange(IEnumerable<Product> entities) => await this.mainRepository.AddRange(entities);

        public void Clear() => throw new NotSupportedException();

        public async Task<IEnumerable<ProductFamily>> GetProductFamiliesNames()
        {
            var families = await this.dbContext.ProductFamily
                .Select(x => new ProductFamily
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToListAsync();

            return families;
        }

        public async Task<IEnumerable<Product>> Get() => await this.mainRepository.Get();

        public async Task<Product> GetByKey(params object[] keyValues)
        {
            return await this.mainRepository.Query()
                .Include(x => x.Properties)
                    .ThenInclude(z => z.Property)
                .Include(x => x.Brand)
                .FirstOrDefaultAsync(x => x.Key == keyValues[0].ToString());
        }

        public async Task<Product> GetById(int id)
        {
            return await this.mainRepository.Query()
                .Include(x => x.Properties)
                    .ThenInclude(z => z.Property)
                .Include(x => x.Brand)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task Remove(Product entity) => await this.mainRepository.Remove(entity);

        public async Task RemoveByKey(params object[] keyValues)
        {
            var existing = await this.mainRepository.GetByKey(keyValues);

            if (existing == null)
            {
                throw new ArgumentNullException("Product does not exist!");
            }

            await this.mainRepository.Remove(existing);
        }

        public async Task Update(Product entity)
        {
            var existing = await this.mainRepository.GetByKey(entity.Key);

            if (existing == null)
            {
                throw new ArgumentNullException("Product does not exist!");
            }

            await this.mainRepository.Update(entity);
        }

        public async Task<GetCmSupport> GetCmExport()
        {
            var oteloProducts = await this.dbContext.ProductHardware
                .Include(x => x.Product)
                    .ThenInclude(x => x.Brand)
                .Include(x => x.Hardware)
                .Where(x => x.Product.Brand.Key == BrandKeys.Otelo)
                .Select(x => new OteloCmSupport
                {
                    ProductKey = x.Product.Key,
                    HardwareKey = x.Hardware.Key,
                    CmKey = x.CmKey
                })
                .ToListAsync();

            var oteloOptions = await this.dbContext.Option
                .Where(x => x.Brand.Key == BrandKeys.Otelo && x.OsfKey != null)
                .Select(x => new OteloCmSupport
                {
                    ProductKey = x.Key,
                    CmKey = x.OsfKey
                })
                .ToListAsync();

            var otelo = oteloProducts.Concat(oteloOptions).ToList();

            // await this.dbContext.Products
            //    .Where(x => x.BrandId == 2)
            //    .Select(x => new OteloCmSupport
            //    {
            //        ProductKey = x.Key,
            //        HardwareKey = x.ProductHardware.Where(p => p.ProductId == x.Id).FirstOrDefault().Hardware.Key,
            //        CmKey = x.ProductHardware.Where(p => p.ProductId == x.Id).FirstOrDefault().CmKey
            //    })
            //    .ToListAsync();

            var vfHardwares = await this.dbContext.Hardware
                .Where(x => x.BrandId == 1)
                .Select(x => new VfCmSupport
                {
                    Key = x.Key,
                    OsfKey = x.OsfKey,
                })
                .ToListAsync();

            var vfProducts = await this.dbContext.Products
                .Where(x => x.BrandId == 1)
                .Select(x => new VfCmSupport
                {
                    Key = x.Key,
                    OsfKey = x.OsfKey,
                })
                .ToListAsync();

            var vfOptions = await this.dbContext.Option
                .Where(x => x.BrandId == 1)
                .Select(x => new VfCmSupport
                {
                    Key = x.Key,
                    OsfKey = x.OsfKey,
                })
                .ToListAsync();

            var vf = vfHardwares.Concat(vfProducts).Concat(vfOptions).ToList();

            var dslProducts = await this.dbContext.Products
               .Where(x => x.BrandId == 4)
               .Select(x => new DslCmSupport
               {
                   Key = x.Key,
                   OsfKey = x.OsfKey,
               })
               .ToListAsync();

            var dslHardwares = await this.dbContext.Hardware
               .Where(x => x.BrandId == 4)
               .Select(x => new DslCmSupport
               {
                   Key = x.Key,
                   OsfKey = x.OsfKey,
               })
               .ToListAsync();

            var dslOptions = await this.dbContext.Option
               .Where(x => x.BrandId == 4)
               .Select(x => new DslCmSupport
               {
                   Key = x.Key,
                   OsfKey = x.OsfKey,
               })
               .ToListAsync();

            var dsl = dslHardwares.Concat(dslProducts).Concat(dslOptions).ToList();

            var mongoConnectionString = this.configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");

            MongoUrl url = new MongoUrl(mongoConnectionString);
            MongoClient client = new MongoClient(url);
            var mongoDb = client.GetDatabase(url.DatabaseName);
            var collection = mongoDb.GetCollection<CmSupportEntity>(typeof(CmSupportEntity).Name);
            var filterProducts = Builders<CmSupportEntity>.Filter.Empty;

            var allProducts = await collection.Find(filterProducts).ToListAsync();

            var cableProducts = allProducts.Select(x => new CableCmSupport
            {
                Brand = x.Brand,
                ProductKey = x.Key,
                OsfKey = x.OsfKey,
            })
            .Where(x => !string.IsNullOrEmpty(x.OsfKey))
            .Distinct().ToList();

            var getCmSupport = new GetCmSupport
            {
                Otelo = otelo,
                Vf = vf,
                Dsl = dsl,
                Cable = cableProducts,
            };

            return getCmSupport;
        }

        public IEnumerable<PropertyType> GetPropertyTypes() => this.dbContext.PropertyType.ToList();

        public IEnumerable<ProductProperty> GetProductProperties(int id)
            => this.dbContext.ProductProperty.Where(x => x.ProductId == id).ToList();

        public async Task<Product> GetCached(string key) => await this.mainRepository.GetCached(key);

        public async Task<LinqFilterResponse> LinqFilter(ProductFilterCriteria model)
        {
            return await this.mainRepository.LinqFilter(model);
        }

        public async Task<IEnumerable<ProductCategory>> GetProductCategories() => await this.dbContext.ProductCategory.ToListAsync();
    }
}
