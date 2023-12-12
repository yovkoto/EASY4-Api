namespace Light.Easy.EPM.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Shared.DataAccess;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.BusinessLogic;
    using Light.Easy.Web.EPM.DataAccess;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.Constants;
    using Microsoft.EntityFrameworkCore;

    public class BrandService : IBrandService
    {
        private readonly ContainerCache containerCache;
        private readonly IBrandRepository mainRepository;
        private readonly EpmDbContext dbContext;
        private readonly ICache cache;
        private readonly string connectionString;

        public BrandService(
            IBrandRepository mainRepository,
            EpmDbContext dbContext,
            ICache cache)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
            this.cache = cache;
            this.connectionString = dbContext.ConnectionString;
            this.containerCache = new ContainerCache(this, cache);
        }

        public async Task<Brand> Add(Brand entity) => await this.mainRepository.Add(entity);

        public Task<IEnumerable<Brand>> AddRange(IEnumerable<Brand> entities) => throw new NotSupportedException();

        public void Clear() => throw new NotSupportedException();

        public async Task<IEnumerable<Brand>> Get() => await this.mainRepository.Get();

        public async Task<Brand> GetByKey(params object[] keyValues)
        {
            // #if DEBUG
            // return await this.GetByKeyFaster(keyValues);
            // #endif
            var b = await this.mainRepository.Query()
                  .Where(x => x.Key == keyValues[0].ToString())
                  .Include(x => x.Products).ThenInclude(x => x.Family)
                  .Include(x => x.Products).ThenInclude(x => x.Properties).ThenInclude(x => x.Property)
                  // .ThenInclude(z => z.productHardware)
                  // .ThenInclude(y => y.optionMaps)
                  // .Include(x => x.Options)
                  // .Include(x => x.Hardware)
                  .FirstOrDefaultAsync();

            b.Options = this.mainRepository.GetOptions(b.Id);
            b.Hardware = this.mainRepository.GetHardware(b.Id);
            b.ProductHardware = this.mainRepository.GetProductHardware().ToList();
            b.Maps = this.mainRepository.GetMaps().ToList();
            b.Excludes = this.mainRepository.GetExcludes().ToList();

            return b;
        }

        public async Task<Brand> GetByKeyFaster(params object[] keyValues)
        {
            Brand brand = new Brand();

            if (keyValues[0].ToString() == BrandKeys.Vodafone)
            {
                Mapper mapper = new Mapper(this.connectionString);

                IDBMap getBrandId = mapper.Map(@$"Select Id from epm.Brand where [Key] = '{keyValues[0]}'");

                IEnumerable<Brand> extractedBrand = getBrandId.Get<Brand>();
                int brandId = extractedBrand.ElementAt(0).Id;

                IDBMap response = mapper.Map(
                    $"SELECT f.* FROM epm.ProductFamily AS f JOIN epm.Product AS p ON p.FamilyId = f.Id WHERE p.BrandId = {brandId} GROUP BY f.Name, f.Id, f.Sort",
                    $"Select * from [epm].[Product] where BrandId = {brandId}",
                    $"Select * from [epm].[Option] where BrandId = {brandId}",
                    $"Select * from [epm].[Hardware] where BrandId = {brandId}",
                    $"SELECT prop.* FROM epm.ProductProperty AS prop JOIN epm.Product AS p ON prop.ProductId = p.Id JOIN epm.Brand AS b ON p.BrandId = b.Id WHERE b.Id = {brandId}",
                    $"SELECT pr.* FROM [epm].[PropertyType] AS pr JOIN epm.ProductProperty AS prop ON pr.Id = prop.PropertyId LEFT JOIN epm.Product AS p ON p.id = prop.ProductId LEFT JOIN epm.Brand AS b ON b.Id = p.BrandId WHERE b.Id = {brandId}");

                List<Product> products = new List<Product>(response.Get<Product>());
                List<Option> options = new List<Option>(response.Get<Option>());
                List<Hardware> hardware = new List<Hardware>(response.Get<Hardware>());
                List<ProductFamily> family = new List<ProductFamily>(response.Get<ProductFamily>());
                List<ProductProperty> productProperty = new List<ProductProperty>(response.Get<ProductProperty>());
                List<PropertyType> propertyType = new List<PropertyType>(response.Get<PropertyType>());

                for (int i = 0; i < products.Count; i++)
                {
                    for (int j = 0; j < family.Count; j++)
                    {
                        if (products[i].FamilyId == family[j].Id)
                        {
                            products[i].Family = new ProductFamily
                            {
                                Id = family[j].Id,
                                Name = family[j].Name,
                                Sort = family[j].Sort,
                            };
                        }
                    }
                }

                for (int i = 0; i < products.Count; i++)
                {
                    for (int j = 0; j < productProperty.Count; j++)
                    {
                        if (products[i].Id == productProperty[j].ProductId)
                        {
                            products[i].Properties = new List<ProductProperty>();

                            PropertyType matchingPropertyType = propertyType.FirstOrDefault(p => p.Id == productProperty[j].PropertyId);

                            products[i].Properties.Add(new ProductProperty
                            {
                                Id = productProperty[j].Id,
                                Value = productProperty[j].Value,
                                ProductId = productProperty[j].ProductId,
                                PropertyId = productProperty[j].ProductId,
                                Property = matchingPropertyType
                            });
                        }
                    }
                }

                brand.Products = products;
                brand.Options = options;
                brand.Hardware = hardware;
            }
            else
            {
                brand = await this.mainRepository.Query()
                      .Where(x => x.Key == keyValues[0].ToString())
                      .Include(x => x.Products).ThenInclude(x => x.Family)
                      .Include(x => x.Products).ThenInclude(x => x.Properties).ThenInclude(x => x.Property)
                      // .ThenInclude(z => z.productHardware)
                      // .ThenInclude(y => y.optionMaps)
                      // .Include(x => x.Options)
                      // .Include(x => x.Hardware)
                      .FirstOrDefaultAsync();

                brand.Options = this.mainRepository.GetOptions(brand.Id);
                brand.Hardware = this.mainRepository.GetHardware(brand.Id);
            }

            brand.ProductHardware = this.mainRepository.GetProductHardware().ToList();
            brand.Maps = this.mainRepository.GetMaps().ToList();
            brand.Excludes = this.mainRepository.GetExcludes().ToList();

            return brand;
        }

        public async Task<Brand> All()
        {
            Brand b = await this.mainRepository.Query()
                .Include(x => x.Products)
                .Include(x => x.Options)
                .Include(x => x.Hardware)
                .FirstOrDefaultAsync();

            b.ProductHardware = this.mainRepository.GetProductHardware().ToList();
            b.Maps = this.mainRepository.GetMaps().ToList();
            b.Excludes = this.mainRepository.GetExcludes().ToList();

            return b;
        }

        public async Task Remove(Brand entity) => await this.mainRepository.Remove(entity);

        public async Task RemoveByKey(params object[] keyValues)
        {
            Brand existing = await this.mainRepository.GetByKey(keyValues)
                ?? throw new ArgumentNullException("Brand does not exist!");

            await this.mainRepository.Remove(existing);
        }

        public async Task Update(Brand entity)
        {
            Brand existing = await this.mainRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == entity.Id)
                ?? throw new ArgumentNullException("Brand does not exist!");

            await this.mainRepository.Update(entity);
        }

        public async Task<List<BrandEPM>> Export()
        {
            var brandDynamic = new List<BrandEPM>();
            var brands = this.GetAllBrands();
            var brandOptionGroups = await this.GetAllOptionsGroup();
            var propertyTypes = this.GetPropertyTypes().ToList();
            var properties = this.GetObjectProperties();

            foreach (var b in brands)
            {
                b.ProductHardware = this.mainRepository.GetProductHardware()
                    .Include(x => x.Hardware)
                    .ToList();

                b.Hardware ??= this.mainRepository.GetHardware(b.Id);

                if (b != null)
                {
                    var optionActions = new List<OptionAction>();
                    var optionRules = new List<OptionRule>();
                    b.Options = this.GetOptions(b.Id).ToList();

                    if (b.Options.Count() > 0)
                    {
                        var oIds = b.Options.Select(x => x.Id).ToList();
                        if (oIds.Count() > 0)
                        {
                            optionActions = this.GetOptionsActionsForExport(oIds).ToList();
                            optionRules = this.GetOptionRulesForExport(oIds).ToList();
                        }
                    }

                    b.OptionGroups = brandOptionGroups.First(og => og.Id == b.Id).OptionGroups;

                    BrandEPM res = new BrandEPM(b)
                    {
                        PropertyTypes = propertyTypes,
                        Properties = properties
                    };

                    brandDynamic.Add(res.Auto(optionActions, optionRules));
                }
            }

            await this.containerCache.Update((x) =>
            {
                x.Brands = brandDynamic;
            });

            return brandDynamic;
        }

        public async Task<Brand> GetByKeyProduct(params object[] keyValues)
        {
            var b = await this.mainRepository.Query()
               .Where(x => x.Key == keyValues[0].ToString())
               .Include(x => x.Products).ThenInclude(x => x.Family)
               .Include(x => x.Products)
                   .ThenInclude(x => x.ProductHardware)
                   .ThenInclude(x => x.OptionMaps)
                   .ThenInclude(x => x.Option)
               .FirstOrDefaultAsync();

            b.ProductHardware = this.mainRepository.GetProductHardware()
                .Include(x => x.Hardware).ToList();

            return b;
        }

        public IEnumerable<Brand> GetAllBrands()
        {
            var b = this.mainRepository.Query()

               // .Where(x=>x.Key == BrandKeys.Vodafone)
               // .Include(x => x.Hardware)
               .Include(x => x.Products).ThenInclude(x => x.Family)
               .Include(x => x.Products).ThenInclude(x => x.Category)
               .Include(x => x.Products)
                   .ThenInclude(x => x.ProductHardware)
                   .ThenInclude(x => x.OptionMaps)
                   .ThenInclude(x => x.Option)
                .AsSplitQuery()
                .AsAsyncEnumerable();

            return (IEnumerable<Brand>)b;
        }

        public async Task<IEnumerable<Brand>> GetAllOptionsGroup()
        {
            var b = this.mainRepository.Query()
               .Include(x => x.OptionGroups)
                    .ThenInclude(x => x.Option)
                .Include(x => x.OptionGroups)
                    .ThenInclude(x => x.Product)
                .Include(x => x.OptionGroups)
                    .ThenInclude(x => x.Hardware)
                .Include(x => x.OptionGroups)
                    .ThenInclude(x => x.OptionOptionGroups)
                    .ThenInclude(x => x.Option)
                 .AsAsyncEnumerable();
            return (IEnumerable<Brand>)b;
        }

        public async Task<Brand> GetByKeyOptionGroup(params object[] keyValues) => await this.mainRepository.Query()
                  .Where(x => x.Key == keyValues[0].ToString())
              .Include(x => x.OptionGroups)
                   .ThenInclude(x => x.Option)
               .Include(x => x.OptionGroups)
                   .ThenInclude(x => x.Product)
               .Include(x => x.OptionGroups)
                   .ThenInclude(x => x.Hardware)
               .Include(x => x.OptionGroups)
                   .ThenInclude(x => x.OptionOptionGroups)
                   .ThenInclude(x => x.Option)
                .FirstOrDefaultAsync();

        // use this only for propertie which is not in brand directly
        // with no tracking and Include - will take the data faster from db
        // with tracking will take the current context chenges in Export from first brand query
        public IEnumerable<Option> GetOptions(int id)
            => this.dbContext.Option.Where(x => x.BrandId == id)
            .Include(x => x.Family)
            .Include(x => x.ExcludesOptions)
                .ThenInclude(x => x.Option)
            .ToList();

        public IEnumerable<OptionRule> GetOptionRulesForExport(List<int> ids)
            => this.dbContext.OptionRule.Where(x => ids.Contains(x.OptionId)).ToList();

        public IEnumerable<OptionAction> GetOptionsActionsForExport(List<int> ids)
            => this.dbContext.OptionAction.Where(x => ids.Contains(x.OptionId)).ToList();

        public IEnumerable<PropertyType> GetPropertyTypes() => this.dbContext.PropertyType.ToList();

        public Dictionary<Type, List<IPropertyObject>> GetObjectProperties() => new Dictionary<Type, List<IPropertyObject>>
            {
                { typeof(ProductProperty), this.dbContext.ProductProperty.Select(x => (IPropertyObject)x).ToList() },
                { typeof(OptionProperty), this.dbContext.OptionProperty.Select(x => (IPropertyObject)x).ToList() },
                { typeof(HardwareProperty), this.dbContext.HardwareProperty.Select(x => (IPropertyObject)x).ToList() }
            };
    }
}
