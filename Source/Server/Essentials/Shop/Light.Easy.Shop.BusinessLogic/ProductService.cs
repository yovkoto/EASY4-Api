namespace Light.Easy.Shop.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Shop.Abstractions;
    using Light.Easy.Shop.DataAccess;
    using Light.Easy.Shop.Domain;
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

        public async Task<ProductDTO> Add(ProductDTO entity)
        {
            var product = MappingProfile.MapperInstance.Map<Product>(entity);
            await this.mainRepository.Add(product);
            return MappingProfile.MapperInstance.Map<ProductDTO>(product);
        }

        public Task<Domain.DTO.ProductDTO> Add(Domain.DTO.ProductDTO entity) => throw new System.NotImplementedException();

        public async Task<IEnumerable<ProductDTO>> AddRange(IEnumerable<ProductDTO> entities)
        {
            var products = MappingProfile.MapperInstance.Map<IEnumerable<ProductDTO>, IEnumerable<Product>>(entities);
            await this.mainRepository.AddRange(products);
            return entities;
        }

        public Task<IEnumerable<Domain.DTO.ProductDTO>> AddRange(IEnumerable<Domain.DTO.ProductDTO> entities) => throw new System.NotImplementedException();
        public async void Clear() => await this.mainRepository.Clear();
        public async Task<IEnumerable<Domain.DTO.ProductDTO>> Get()
        {
            var products = await this.mainRepository.Get();
            var res = products.Select(x => new Domain.DTO.ProductDTO { Id = x.Id, Name = x.Name });
            return res;
           // return MappingProfile.MapperInstance.Map<IEnumerable<Product>, IEnumerable<Domain.DTO.ProductDTO>>(products);
           // return test;
        }

        //public async Task<IEnumerable<Domain.DTO.ProductDTO>> Get()
        //{
        //    var products = await this.mainRepository.Get();
        //    return MappingProfile.MapperInstance.Map<IEnumerable<Product>, IEnumerable<Domain.DTO.ProductDTO>>(products);
        //}

        public async Task<Domain.DTO.ProductDTO> GetByKey(params object[] keyValues)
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

            return MappingProfile.MapperInstance.Map<Domain.DTO.ProductDTO>(product);
        }

        public async Task Remove(ProductDTO entity)
        {
            var product = MappingProfile.MapperInstance.Map<Product>(entity);
            await this.mainRepository.Remove(product);
        }

        public Task Remove(Domain.DTO.ProductDTO entity) => throw new System.NotImplementedException();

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

        public async Task Update(ProductDTO entity)
        {
            if (await this.GetByKey(entity.Id) == null)
            {
                throw new EasyException(ErrorCodes.Shop.ProductNotFound);
            }

            var product = MappingProfile.MapperInstance.Map<Product>(entity);
            await this.mainRepository.Update(product);
        }

        public Task Update(Domain.DTO.ProductDTO entity) => throw new System.NotImplementedException();
        //Task<IEnumerable<Domain.DTO.ProductDTO>> IReadService<Domain.DTO.ProductDTO>.Get() => throw new System.NotImplementedException();
        Task<Domain.DTO.ProductDTO> IReadService<Domain.DTO.ProductDTO>.GetByKey(params object[] keyValues) => throw new System.NotImplementedException();
    }
}
