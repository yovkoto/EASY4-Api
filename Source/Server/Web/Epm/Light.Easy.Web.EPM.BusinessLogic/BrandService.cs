namespace Light.Easy.EPM.BusinessLogic
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.EPM.DataAccess;
    using Light.Easy.Web.EPM.Domain;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class BrandService : IBrandService
    {
        private readonly IBrandRepository mainRepository;
        private readonly EpmDbContext dbContext;

        public BrandService(IBrandRepository mainRepository, EpmDbContext dbContext)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
        }

        public async Task<Brand> Add(Brand entity) => await this.mainRepository.Add(entity);

        public Task<IEnumerable<Brand>> AddRange(IEnumerable<Brand> entities) => throw new NotSupportedException();

        public void Clear() => throw new NotSupportedException();

        public async Task<IEnumerable<Brand>> Get() => await this.mainRepository.Get();

        public async Task<Brand> GetByKey(params object[] keyValues)
        {
            var b = await this.mainRepository.Query()
                  .Where(x => x.Key == keyValues[0].ToString())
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

        //public async Task<dynamic> Export(string key)
        //{
        //    var b = await this.GetByKeyProduct(key);

        //    if (b != null)
        //    {
        //        var propertyTypes = this.GetPropertyTypes();
        //        var productProperties = this.GetPropertyTypes();
        //        var optionActions = new List<OptionAction>();
        //        var optionRules = new List<OptionRule>();
        //        var optionGroup = new List<dynamic>();
        //        var options = this.GetOptions(b.Id).ToList();

        //        if (options.Count() > 0)
        //        {
        //            var oIds = options.Select(x => x.Id).ToList();
        //            if (oIds.Count() > 0)
        //            {
        //                optionActions = this.GetOptionsActionsForExport(oIds).ToList();
        //                optionRules = this.GetOptionRulesForExport(oIds).ToList();
        //            }
        //        }

        //        optionGroup = this.GetOptionGroup(key).ToList();

        //        BrandEPM res = new BrandEPM(b.Id, b.Key, b.Name);

        //        return res.Auto(optionActions, optionRules, optionGroup, b);
        //    }
        //    return null;
        //}

        public async Task<dynamic> Export()
        {
            var brandDynamic = new List<dynamic>();
            var brands = await this.GetAllProducts();

            foreach (var b in brands.Where(x=>x.Key == BrandKeys.Vodafone))
            {
                b.ProductHardware = this.mainRepository.GetProductHardware()
                    .Include(x => x.Hardware)
                    .ToList();

                if (b != null)
                {
                    var optionActions = new List<OptionAction>();
                    var optionRules = new List<OptionRule>();
                    var optionGroup = new List<dynamic>();

                    var options = this.GetOptions(b.Id).ToList();

                    if (options.Count() > 0)
                    {
                        var oIds = options.Select(x => x.Id).ToList();
                        if (oIds.Count() > 0)
                        {
                            optionActions = this.GetOptionsActionsForExport(oIds).ToList();
                            optionRules = this.GetOptionRulesForExport(oIds).ToList();
                        }
                    }
                    optionGroup = this.GetOptionGroup(b.Key).ToList();
                    BrandEPM res = new BrandEPM(b.Id, b.Key, b.Name, this.GetPropertyTypes().ToList(), this.GetProductProperties().ToList());
                    brandDynamic.Add(res.Auto(optionActions, optionRules, optionGroup, b));
                }
            }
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

        public async Task<IEnumerable<Brand>> GetAllProducts()
        {
            var b =
            this.mainRepository.Query()
               .Include(x => x.Products).ThenInclude(x => x.Family)
               .Include(x => x.Products)
                   .ThenInclude(x => x.ProductHardware)
                   .ThenInclude(x => x.OptionMaps)
                   .ThenInclude(x => x.Option)
                   .AsAsyncEnumerable();

            return (IEnumerable<Brand>)b;
        }

        public IEnumerable<dynamic> GetOptionGroup(string brandKey)
        {

            var og =
              this.dbContext.OptionGroup
              .Join(this.dbContext.Brand, x => x.BrandId, b => b.Id, (x, b) => new { G = x, B = b.Key })
              .GroupJoin(this.dbContext.Option, x => x.G.OptionId, o => o.Id, (x, o) => new { G = x, O = o, B = x.B })
                  .SelectMany(xo => xo.O.DefaultIfEmpty(), (x, o) => new { G = x.G, O = o, B = x.B })
              .GroupJoin(this.dbContext.Hardware, x => x.G.G.HardwareId, h => h.Id, (x, h) => new { G = x.G, O = x.O, H = h, B = x.B })
                  .SelectMany(xh => xh.H.DefaultIfEmpty(), (x, h) => new { G = x.G, O = x.O, H = h, B = x.B })
              .GroupJoin(this.dbContext.Products, x => x.G.G.ProductId, p => p.Id, (x, p) => new { G = x.G, O = x.O, H = x.H, P = p, B = x.B })
                  .SelectMany(xp => xp.P.DefaultIfEmpty(), (x, p) => new { G = x.G, O = x.O, H = x.H, P = p, B = x.B })

              .GroupJoin(this.dbContext.OptionGroupOption, x => x.G.G.Id, ogo => ogo.OptionGroupId, (x, ogo) => new { G = x, OGO = ogo, O = x.O, H = x.H, P = x.P, B = x.B })
                  .SelectMany(xo => xo.OGO.DefaultIfEmpty(), (x, ogo) => new { G = x.G, OGO = ogo, O = x.O, H = x.H, P = x.P, B = x.B })
              .GroupJoin(this.dbContext.Option, x => x.OGO.OptionId, oo => oo.Id, (x, oo) => new { G = x, OO = oo, O = x.O, H = x.H, P = x.P, B = x.B })
                  .SelectMany(xo => xo.OO.DefaultIfEmpty(), (x, oo) => new { G = x.G, OO = oo, O = x.O, H = x.H, P = x.P, B = x.B })
              .Where(x => x.B == brandKey)
                 .Select(x => new Tuple<string, string, string, string, int?, int?, int?, Tuple<string>>
                 (

                     x.B,
                     x.P.Key,
                     x.H.Key,
                     x.O.Key,
                     x.G.G.G.G.BusinesscaseId,
                     x.G.G.G.G.ActivationTypeId,
                     x.G.G.G.G.TypeId,
                     new Tuple<string>(x.OO.Key)
                  )).ToList();

            return og;
        }

        public IEnumerable<Option> GetOptions(int id)
            => this.dbContext.Option.Where(x => x.BrandId == id).ToList();

        public IEnumerable<OptionRule> GetOptionRulesForExport(List<int> ids)
            => this.dbContext.OptionRule.Where(x => ids.Contains(x.OptionId))
                .AsNoTracking()
                .ToList();

        public IEnumerable<OptionAction> GetOptionsActionsForExport(List<int> ids)
            => this.dbContext.OptionAction.Where(x => ids.Contains(x.OptionId))
                .AsNoTracking()
                .ToList();

        public IEnumerable<PropertyType> GetPropertyTypes() => this.dbContext.PropertyType.ToList();

        public IEnumerable<ProductProperty> GetProductProperties(int id = 0)
            => id == 0 ? this.dbContext.ProductProperty.ToList() : this.dbContext.ProductProperty.Where(x => x.ProductId == id).ToList();
    }
}
