namespace Light.Easy.Web.EPM.BusinessLogic
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.EPM.Abstractions;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class OsfService : IOsfService
    {
        private readonly IOsfRepository mainRepository;
        private readonly EpmDbContext dbContext;

        public OsfService(EpmDbContext dbContext, IOsfRepository mainRepository)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
        }

        public async Task<OsfPropertyMap> Add(OsfPropertyMap entity) => await this.mainRepository.Add(entity);

        public async Task<IEnumerable<OsfPropertyMap>> AddRange(IEnumerable<OsfPropertyMap> entities) => await this.mainRepository.AddRange(entities);

        public void Clear() => throw new NotImplementedException();

        public async Task<IEnumerable<OsfPropertyMap>> Get() => await this.mainRepository.Get();

        public async Task<OsfPropertyMap> GetByKey(params object[] keyValues) => await this.mainRepository.GetByKey(keyValues);

        public IEnumerable<OsfPropertyMap> GetPropertyMaps() => this.dbContext.OsfPropertyMaps.ToList();

        public IEnumerable<ProductHardwareOption> GetOptionMaps()
        {
            return this.dbContext.OptionMap
                .Join(this.dbContext.Option, m => m.OptionId, o => o.Id, (m, o) => new { M = m, O = o })
                .Join(this.dbContext.ProductHardware, x => x.M.ProductHardwareId, ph => ph.Id, (x, ph) => new { M = x.M, O = x.O, PH = ph })
                .Join(this.dbContext.Products, x => x.PH.ProductId, p => p.Id, (x, p) => new { M = x.M, O = x.O, PH = x.PH, P = p })
                .Join(this.dbContext.Hardware, x => x.PH.HardwareId, h => h.Id, (x, h) => new { M = x.M, O = x.O, PH = x.PH, P = x.P, H = h })
                .Join(this.dbContext.Brand, x => x.P.BrandId, b => b.Id, (x, b) => new { M = x.M, O = x.O, PH = x.PH, P = x.P, H = x.H, B = b })
                .Where(x => x.B.Key == BrandKeys.Vodafone || x.B.Key == BrandKeys.Tivano)
                .Select(x => new ProductHardwareOption()
                {
                    Brand = x.B.Key,
                    ProductKey = x.P.Key,
                    ProductOsfKey = x.P.OsfKey,
                    HardwareKey = x.H.Key,
                    HardwareOsfKey = x.H.OsfKey,
                    OptionKey = x.O.Key,
                    OptionOsfKey = x.O.OsfKey,
                    BusinessCase = x.M.BusinessCase,
                    ActivationType = x.M.ActivationType,
                    Mandatory = x.M.Mandatory,
                    ServiceType = (EServiceType)x.O.Type,
                    ConfigType = (EConfigTypeProductSubService)x.M.ConfigTypeId
                }).ToList();
        }

        public async Task Update(OsfPropertyMap entity)
        {
            var existing = await this.mainRepository.Query().AsNoTracking().FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (existing == null)
            {
                throw new ArgumentNullException("Option does not exist!");
            }

            await this.mainRepository.Update(entity);
        }

        public async Task Remove(OsfPropertyMap entity) => await this.mainRepository.Remove(entity);

        public async Task RemoveByKey(params object[] keyValues)
        {
            var existing = await this.mainRepository.GetByKey(keyValues);

            if (existing == null)
            {
                throw new ArgumentNullException("Option does not exist!");
            }

            await this.mainRepository.Remove(existing);
        }
    }
}
