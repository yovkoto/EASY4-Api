namespace Light.Easy.EPM.BusinessLogic
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Linq;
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
        public IEnumerable<Product> AddRange(IEnumerable<Product> entities) => throw new NotImplementedException();

        public async Task<Product> All()
        {
            return await this.mainRepository.Query().FirstOrDefaultAsync();
        }

        public void Clear() => throw new NotImplementedException();

        public async Task<IEnumerable<Product>> Get()
        {
            return await this.mainRepository.Query().ToListAsync();
        }

        public async Task<Product> GetById(int key)
        {
            return await this.mainRepository.Query().FirstOrDefaultAsync(x => x.Id == key);
        }

        public async Task<Product> GetByKey(string key)
        {
            return await this.mainRepository.Query()
                .Where(x => x.Key == key)
                .Include(x => x.Properties)
                    .ThenInclude(z => z.Property)
                .Include(x => x.Brand)
                .FirstOrDefaultAsync();
        }

        public Task Remove(Product entity) => throw new NotImplementedException();
        public async Task RemoveByKey(int key)
        {
            var existing = await this.mainRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == key);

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
