using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Light.Easy.Store.BusinessLogic
{
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository mainRepository;

        public BrandService(IBrandRepository mainRepository)
        {
            this.mainRepository = mainRepository ?? throw new ArgumentNullException(nameof(mainRepository));
        }

        public async Task<IQueryable<Brand>> All()
        {
            return this.mainRepository.Query()
                .Include(x => x.products)
                .Include(x => x.options)
                .Include(x => x.hardware);
        }

        public IEnumerable<Brand> Get()
        {
            return this.mainRepository.Query().ToList();
        }

        public Brand GetById(int key)
        {
            return this.mainRepository.Query().FirstOrDefault(x => x.id == key);
        }

        public Brand GetByKey(string key)
        {
            return this.mainRepository.Query()
                .Where(x => x.key == key)
                .Include(x => x.products).ThenInclude(z=>z.productHardware).ThenInclude(y=>y.optionMaps)
                .Include(x => x.options)
                .Include(x => x.hardware)
                .FirstOrDefault();
        }
    }
}
