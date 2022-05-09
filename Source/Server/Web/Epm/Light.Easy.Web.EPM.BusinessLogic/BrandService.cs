namespace Light.Easy.EPM.BusinessLogic
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Web.EPM.DataAccess;
    using Light.Easy.Web.EPM.Domain;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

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

        public async Task<dynamic> Export(string key)
        {
            var b = this.GetBrandByKey(key);
            var br = MappingProfile.MapperInstance.Map<BrandDTO>(b);
            if (b != null)
            {
                var optionActions = new List<OptionAction>();
                var optionRules = new List<OptionRule>();
                var optionGroup = new List<dynamic>();

                var products = await this.GetByKeyProduct(key);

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
                optionGroup = this.GetOptionGroup(key).ToList();
                BrandEPM res = new BrandEPM(b.Id, b.Key, br);
                return res.Auto(optionActions, optionRules, optionGroup, products);
            }
            return null;
        }


        public IEnumerable<dynamic> GetOptionMaps(string brandKey)
        {
            return this.dbContext.OptionMap
                .Join(this.dbContext.Option, m => m.OptionId, o => o.Id, (m, o) => new { M = m, O = o })
                .Join(this.dbContext.ProductHardware, x => x.M.ProductHardwareId, ph => ph.Id, (x, ph) => new { M = x.M, O = x.O, PH = ph })
                .Join(this.dbContext.Products, x => x.PH.ProductId, p => p.Id, (x, p) => new { M = x.M, O = x.O, PH = x.PH, P = p })
                .Join(this.dbContext.Hardware, x => x.PH.HardwareId, h => h.Id, (x, h) => new { M = x.M, O = x.O, PH = x.PH, P = x.P, H = h })
                .Join(this.dbContext.Brand, x => x.P.BrandId, b => b.Id, (x, b) => new { M = x.M, O = x.O, PH = x.PH, P = x.P, H = x.H, B = b })
                .Where(x => x.B.Key == brandKey)
            .Select(x => new Tuple<int, bool?, string, string>
                (x.M.BusinessCaseId, x.M.Mandatory, x.H.Key, x.O.Key)
            ).ToList();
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
                 .Select(x => new Tuple<string, string, string, string, int?, int?, string>
                 (

                     x.B,
                     x.P.Key,
                     x.H.Key,
                     x.O.Key,
                     x.G.G.G.G.BusinesscaseId,
                     x.G.G.G.G.ActivationTypeId,
                     x.OO.Key
                  )).ToList();

            return og;
        }




    public IEnumerable<Option> GetOptions(int id)
            => this.dbContext.Option.Where(x => x.BrandId == id).ToList();

        public IEnumerable<OptionRule> GetOptionRulesForExport(List<int> ids)
           => this.dbContext.OptionRule.Where(x => ids.Contains(x.OptionId))
            //.AsNoTracking()
            .ToList();

        public IEnumerable<OptionAction> GetOptionsActionsForExport(List<int> ids)
          => this.dbContext.OptionAction.Where(x => ids.Contains(x.OptionId))
            //.AsNoTracking()
            .ToList();

        public Brand GetBrandByKey(params object[] keyValues)
        => this.dbContext.Brand.Where(x => x.Key == keyValues[0].ToString())
            //.AsNoTracking()
            .FirstOrDefault();

    }
}
