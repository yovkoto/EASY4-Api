namespace Light.Easy.EPM.BusinessLogic
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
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
            var b = await this.mainRepository.Query()
                .Include(x => x.Products)
                .Include(x => x.Options)
                .Include(x => x.Hardware)
                .FirstOrDefaultAsync();

            b.ProductHardware = this.mainRepository.GetProductHardware().ToList();

            b.Maps = this.mainRepository.GetMaps().ToList();

            b.Excludes = this.mainRepository.GetExcludes().ToList();

            return b;
        }

        public async Task<IEnumerable<Brand>> Get()
            => await this.mainRepository.Query().ToListAsync();

        public async Task<Brand> GetById(int key)
            => await this.mainRepository.Query().FirstOrDefaultAsync(x => x.Id == key);

        public async Task<Brand> GetByKey(string key)
        {
            var b = await this.mainRepository.Query()
                .Where(x => x.Key == key)
                .Include(x => x.Products).ThenInclude(x => x.Family)
                .Include(x => x.Products).ThenInclude(x => x.Properties).ThenInclude(x => x.Property)
                //.ThenInclude(z => z.productHardware)
                //.ThenInclude(y => y.optionMaps)
                .Include(x => x.Options)
                .Include(x => x.Hardware)
                .FirstOrDefaultAsync();

            b.ProductHardware = this.mainRepository.GetProductHardware().ToList();

            b.Maps = this.mainRepository.GetMaps().ToList();

            b.Excludes = this.mainRepository.GetExcludes().ToList();

            return b;
        }
    }
}
