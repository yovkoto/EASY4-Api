namespace Light.Easy.Shop.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Shop.Abstractions;
    using Light.Easy.Shop.DataAccess;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.Domain.DTO;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class ProductService : IProductService
    {
        private readonly IProductRepository mainRepository;
        private readonly ShopDbContext dbContext;

        public ProductService(IProductRepository mainRepository,
            ShopDbContext dbContext)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
        }

        public async Task<ShopProductDTO> Add(ShopProductDTO entity)
        {
            var product = MappingProfile.MapperInstance.Map<Product>(entity);
            await this.mainRepository.Add(product);
            return MappingProfile.MapperInstance.Map<ShopProductDTO>(product);
        }

        public async Task<IEnumerable<ShopProductDTO>> AddRange(IEnumerable<ShopProductDTO> entities)
        {
            var products = MappingProfile.MapperInstance.Map<IEnumerable<ShopProductDTO>, IEnumerable<Product>>(entities);
            await this.mainRepository.AddRange(products);
            return entities;
        }

        public async void Clear() => await this.mainRepository.Clear();

        public async Task<IEnumerable<ShopProductDTO>> Get()
        {
            var products = await this.mainRepository
                .Query()
                .AsNoTracking()
                .Where(p => p.Bookable != null && p.Bookable.Value)
                .ToListAsync();
            return MappingProfile.MapperInstance.Map<IEnumerable<Product>, IEnumerable<ShopProductDTO>>(products);
        }

        public async Task<ShopProductDTO> GetByKey(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0)
            {
                throw new EasyException(ErrorCodes.Shop.KeyNotProvided);
            }

            var all = keyValues
                .Where(x => x != null && int.TryParse(x.ToString(), out _))
                .Select(x => int.Parse(x.ToString()))
                .ToList();

            var product = await this.mainRepository
                  .Query()
                  .FirstOrDefaultAsync(x => all.Contains(x.Id));

            if (product == null)
            {
                throw new EasyException(ErrorCodes.Shop.ProductNotFound);
            }

            return MappingProfile.MapperInstance.Map<ShopProductDTO>(product);
        }

        public async Task<Product> GetByKeyRaw(int id) =>
            await this.mainRepository
                .Query()
                .AsNoTracking()
                .Include(p => p.OrderProducts)
                .FirstOrDefaultAsync(p => p.Id == id);

        public async Task Remove(ShopProductDTO entity)
        {
            var product = MappingProfile.MapperInstance.Map<Product>(entity);
            await this.mainRepository.Remove(product);
        }

        public async Task RemoveByKey(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0)
            {
                throw new EasyException(ErrorCodes.Shop.KeyNotProvided);
            }

            var existing = await this.mainRepository.GetByKey(keyValues);

            if (existing == null)
            {
                throw new EasyException(ErrorCodes.Shop.ProductNotFound);
            }

            await this.mainRepository.Remove(existing);
        }

        public async Task Update(ShopProductDTO entity)
        {
            if (await this.GetByKey(entity.Id) == null)
            {
                throw new EasyException(ErrorCodes.Shop.ProductNotFound);
            }

            var product = MappingProfile.MapperInstance.Map<Product>(entity);
            await this.mainRepository.Update(product);
        }
    }
}
