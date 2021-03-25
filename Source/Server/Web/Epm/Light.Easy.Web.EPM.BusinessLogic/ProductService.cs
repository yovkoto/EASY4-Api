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
        public async Task<Product> All()
        {
            return await this.mainRepository.Query().FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Product>> Get()
        {
            return await this.mainRepository.Query().ToListAsync();
        }

        public async Task<Product> GetById(int key)
        {
            return await this.mainRepository.Query().FirstOrDefaultAsync(x => x.id == key);
        }

        public async Task<Product> GetByKey(string key)
        {
            return await this.mainRepository.Query()
                .Where(x => x.key == key)
                .Include(x => x.properties)
                    .ThenInclude(z => z.property)
                .Include(x => x.brand)
                .FirstOrDefaultAsync();
        }
    }
}
