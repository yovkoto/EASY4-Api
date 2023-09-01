namespace Light.Easy.EPM.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Threading.Tasks;
    using Amazon.Auth.AccessControlPolicy;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.BusinessLogic;
    using Light.Easy.Web.EPM.DataAccess;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.Constants;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;

    public class BrandService : IBrandService
    {
        protected ContainerCache containerCache;

        private readonly IBrandRepository mainRepository;
        private readonly EpmDbContext dbContext;
        private readonly ICache cache;

        public BrandService(
            IBrandRepository mainRepository,
            EpmDbContext dbContext,
            ICache cache)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
            this.cache = cache;

            this.containerCache = new ContainerCache(this, cache);
        }

        public async Task<Brand> Add(Brand entity) => await this.mainRepository.Add(entity);

        public Task<IEnumerable<Brand>> AddRange(IEnumerable<Brand> entities) => throw new NotSupportedException();

        public void Clear() => throw new NotSupportedException();

        public async Task<IEnumerable<Brand>> Get() => await this.mainRepository.Get();

        public async Task<Brand> GetByKey(params object[] keyValues)
        {
            Brand brand;
            if (keyValues[0].ToString() == BrandKeys.Vodafone)
            {
                // there is always timeout error when including hardware and options like in the else statement for vf
                brand = await this.mainRepository.Query().Where(x => x.Key == keyValues[0].ToString())
                        .Include(x => x.Products).ThenInclude(x => x.Family)
                        .Include(x => x.Products).ThenInclude(x => x.Properties).ThenInclude(x => x.Property)
                        .FirstAsync();

                ICollection<Option> options = await this.mainRepository.Query()
                    .Where(x => x.Key == keyValues[0].ToString())
                    .Select(x => x.Options)
                    .FirstOrDefaultAsync();

                ICollection<Hardware> hard = await this.mainRepository.Query()
                    .Where(x => x.Key == keyValues[0].ToString())
                    .Select(x => x.Hardware)
                    .FirstOrDefaultAsync();

                brand.Hardware = hard;
                brand.Options = options;
            }
            else
            {
                brand = await this.mainRepository.Query()
                      .Where(x => x.Key == keyValues[0].ToString())
                      .Include(x => x.Products).ThenInclude(x => x.Family)
                      .Include(x => x.Products).ThenInclude(x => x.Properties).ThenInclude(x => x.Property)
                      // .ThenInclude(z => z.productHardware)
                      // .ThenInclude(y => y.optionMaps)
                      .Include(x => x.Options)
                      .Include(x => x.Hardware)
                      .FirstOrDefaultAsync();
            }

            brand.ProductHardware = this.mainRepository.GetProductHardware().ToList();
            brand.Maps = this.mainRepository.GetMaps().ToList();
            brand.Excludes = this.mainRepository.GetExcludes().ToList();

            return brand;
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

        public async Task Remove(Brand entity) => await this.mainRepository.Remove(entity);

        public async Task RemoveByKey(params object[] keyValues)
        {
            var existing = await this.mainRepository.GetByKey(keyValues);

            if (existing == null)
            {
                throw new ArgumentNullException("Brand does not exist!");
            }

            await this.mainRepository.Remove(existing);
        }

        public async Task Update(Brand entity)
        {
            var existing = await this.mainRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (existing == null)
            {
                throw new ArgumentNullException("Brand does not exist!");
            }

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

                if (b.Hardware == null)
                {
                    b.Hardware = this.mainRepository.GetHardware(b.Id);
                }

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

        public async Task<Brand> GetByKeyOptionGroup(params object[] keyValues)
        {
            var b = await this.mainRepository.Query()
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
            return b;
        }

        // use this only for propertie which is not in brand directly
        // with no tracking and Include - will take the data faster from db
        // with tracking will take the current context chenges in Export from first brand query
        public IEnumerable<Option> GetOptions(int id)
            => this.dbContext.Option.Where(x => x.BrandId == id)
            .Include(x => x.Family)
            .Include(x => x.ExcludesOptions)
                .ThenInclude(x => x.Option)

            // .AsNoTracking()
            .ToList();

        public IEnumerable<OptionRule> GetOptionRulesForExport(List<int> ids)
            => this.dbContext.OptionRule.Where(x => ids.Contains(x.OptionId))

              // .Include(x => x.Option)
              // .AsNoTracking()
              .ToList();

        public IEnumerable<OptionAction> GetOptionsActionsForExport(List<int> ids)
            => this.dbContext.OptionAction.Where(x => ids.Contains(x.OptionId))

             // .Include(x => x.Target)
             // .AsNoTracking()
             .ToList();

        public IEnumerable<PropertyType> GetPropertyTypes() => this.dbContext.PropertyType.ToList();

        public Dictionary<Type, List<IPropertyObject>> GetObjectProperties()
        {
            Dictionary<Type, List<IPropertyObject>> res = new Dictionary<Type, List<IPropertyObject>>();

            res.Add(typeof(ProductProperty), this.dbContext.ProductProperty.Select(x => (IPropertyObject)x).ToList());
            res.Add(typeof(OptionProperty), this.dbContext.OptionProperty.Select(x => (IPropertyObject)x).ToList());
            res.Add(typeof(HardwareProperty), this.dbContext.HardwareProperty.Select(x => (IPropertyObject)x).ToList());

            return res;
        }
    }
}
