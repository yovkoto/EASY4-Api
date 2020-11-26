using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Light.Easy.Store.BusinessLogic
{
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
            return this.mainRepository.Query().FirstOrDefault(x => x.id == key);
        }

        public Product GetByKey(string key)
        {
            return this.mainRepository.Query().FirstOrDefault(x => x.key == key);
        }
    }
}
