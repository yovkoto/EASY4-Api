namespace Light.Easy.Store.BusinessLogic
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class ProductService : IProductService
    {
        private readonly IProductRepository mainRepository;

        public ProductService(IProductRepository mainRepository)
        {
            this.mainRepository = mainRepository ?? throw new ArgumentNullException(nameof(mainRepository));
        }
        public async Task<IQueryable<Product>> All()
        {
            return this.mainRepository.Query();
        }

        public IEnumerable<Product> Get()
        {
            return this.mainRepository.Query().ToList();
        }

        public Product GetById(int key)
        {
            return this.mainRepository.Query().FirstOrDefault(x => x.Id == key);
        }

        public async Task<Product> GetByKey(string key)
        {
            return await this.mainRepository.Query().FirstOrDefaultAsync(x => x.Key == key);
        }
    }
}
