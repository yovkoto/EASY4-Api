namespace Light.Easy.EPM.BusinessLogic
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Web.EPM.BusinessLogic;
    using Light.Easy.Web.EPM.DataAccess;
    using Light.Easy.Web.EPM.Domain;
    using Microsoft.EntityFrameworkCore;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class ProductService : IProductService
    {
        private readonly IProductRepository mainRepository;
        private readonly EpmDbContext dbContext;

        public ProductService(EpmDbContext dbContext,
            IProductRepository mainRepository)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository ?? throw new ArgumentNullException(nameof(mainRepository));
        }

        public async Task<Product> Add(Product entity) => await this.mainRepository.Add(entity);

        public async Task<IEnumerable<Product>> AddRange(IEnumerable<Product> entities) => await this.mainRepository.AddRange(entities);

        public void Clear() => throw new NotSupportedException();

        public async Task<IEnumerable<Product>> Get() => await this.mainRepository.Get();

        public async Task<Product> GetByKey(params object[] keyValues)
        {
            return await this.mainRepository.Query()
                .Include(x => x.Properties)
                    .ThenInclude(z => z.Property)
                .Include(x => x.Brand)
                .FirstOrDefaultAsync(x => x.Key == keyValues[0].ToString());
        }

        public async Task Remove(Product entity) => await this.mainRepository.Remove(entity);

        public async Task RemoveByKey(params object[] keyValues)
        {
            var existing = await this.mainRepository.GetByKey(keyValues);

            if (existing == null)
            {
                throw new ArgumentNullException("Product does not exist!");
            }

            await this.mainRepository.Remove(existing);
        }

        public async Task Update(Product entity)
        {
            var existing = await this.mainRepository.GetByKey(entity.Key);

            if (existing == null)
            {
                throw new ArgumentNullException("Product does not exist!");
            }

            await this.mainRepository.Update(entity);
        }

        public async Task<ProductEPM> Export(string id)
        {
            var o = await this.GetByKey(id);
            var p = MappingProfile.MapperInstance.Map<ProductDTO>(o);
            var pt = (List<PropertyType>)this.GetPropertyTypes();
            var pv = (List<ProductProperty>)this.GetProductProperties(o.Id);

            var res = MappingProfile.MapperInstance
                        .Map(o, new ProductEPM());
            res.PropertyTypes = pt;
            res.PropertyValues = pv;
            //var converter = new ProductJsonConverter(typeof(ProductEPM));
            //var s = JsonConvert.SerializeObject(res, Formatting.Indented, converter);

            //return res.Auto(pt, pv.Where(x => x.ProductId == o.Id).ToList());
            return (ProductEPM) PropertyTreeJson.Apply(res);
        }

        public IEnumerable<PropertyType> GetPropertyTypes() => this.dbContext.PropertyType.ToList();

        public IEnumerable<ProductProperty> GetProductProperties(int id) 
            => this.dbContext.ProductProperty.Where(x => x.ProductId == id).ToList();
    }
}
