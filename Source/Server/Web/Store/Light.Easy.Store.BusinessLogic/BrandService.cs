namespace Light.Easy.Store.BusinessLogic
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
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

        public async Task<Brand> All()
        {
            return await this.mainRepository.Query()
                .Include(x => x.Products)
                .Include(x => x.Options)
                .Include(x => x.Hardware)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Brand>> Get()
            => await this.mainRepository.Query().ToListAsync();

        public async Task<Brand> GetById(int key)
            => await this.mainRepository.Query().FirstOrDefaultAsync(x => x.id == key);

        public async Task<Brand> GetByKey(string key)
        {
            return await this.mainRepository.Query()
                .Where(x => x.key == key)
                .Include(x => x.Products)
                    .ThenInclude(z => z.ProductHardware)
                    .ThenInclude(y => y.OptionMaps)
                .Include(x => x.Options)
                .Include(x => x.Hardware)
                .FirstOrDefaultAsync();
        }
    }
}
