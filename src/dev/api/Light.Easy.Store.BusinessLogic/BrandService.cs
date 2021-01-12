namespace Light.Easy.Store.BusinessLogic
{
    using Light.Easy.Store.DataAccess.Abstractions;
    using Light.Easy.Store.Domain;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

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
                .Include(x => x.Products)
                .Include(x => x.Options)
                .Include(x => x.Hardware);
        }

        public IEnumerable<Brand> Get()
        {
            return this.mainRepository.Query().ToList();
        }

        public Brand GetById(int key)
        {
            return this.mainRepository.Query().FirstOrDefault(x => x.Id == key);
        }

        public Brand GetByKey(string key)
        {
            return this.mainRepository.Query()
                .Where(x => x.Key == key)
                .Include(x => x.Products).ThenInclude(z => z.ProductHardware).ThenInclude(y => y.OptionMaps)
                .Include(x => x.Options)
                .Include(x => x.Hardware)
                .FirstOrDefault();
        }
    }
}
