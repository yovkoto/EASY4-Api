namespace Light.Easy.EPM.BusinessLogic
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class ProductService : IProductService
    {
        private readonly IProductRepository mainRepository;

        public ProductService(IProductRepository mainRepository)
        {
            this.mainRepository = mainRepository ?? throw new ArgumentNullException(nameof(mainRepository));
        }

        public async Task Add(Product entity)
        {
            await this.mainRepository.Add(entity);
        }
        public async Task<IEnumerable<Product>> AddRange(IEnumerable<Product> entities) => await this.mainRepository.AddRange(entities);

        public void Clear() => throw new NotSupportedException();

        public async Task<IEnumerable<Product>> Get() => await this.mainRepository.Get();

        public async Task<Product> GetByKey(params object[] keyValues)
        {
            return await this.mainRepository.Query()
                .Include(x => x.Properties)
                    .ThenInclude(z => z.Property)
                .Include(x => x.Brand)
                .FirstOrDefaultAsync(x => x.Key == keyValues[0].ToString());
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
            var existing = await this.mainRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (existing == null)
            {
                throw new ArgumentNullException("Product does not exist!");
            }

            await this.mainRepository.Update(entity);
        }
    }
}
