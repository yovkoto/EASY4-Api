namespace Light.Easy.EPM.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Web.EPM.DataAccess;
    using Light.Easy.Web.EPM.Domain.Filter;
    using Microsoft.EntityFrameworkCore;

    public class ProductService : IProductService
    {
        private readonly IProductRepository mainRepository;
        private readonly EpmDbContext dbContext;

        public ProductService(
            EpmDbContext dbContext,
            IProductRepository mainRepository)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository ?? throw new ArgumentNullException(nameof(mainRepository));
        }

        public async Task<Product> Add(Product entity) => await this.mainRepository.Add(entity);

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
