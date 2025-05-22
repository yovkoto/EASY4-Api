namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class HardwareRepository : BaseKeyableActiveRedisReadWriteRepo<Hardware, string, DbContext>, IHardwareRepository
    {
        private readonly DbContext dbContext;
        private readonly ICache cache;

        public HardwareRepository(EpmDbContext dbContext, ICache cache)
            : base()
        {
            this.dbContext = dbContext;
            this.cache = cache;
        }

        protected override DbContext GetDbContext() => this.dbContext;

        protected override ICache GetCacheContext() => this.cache;

        public async Task<Dictionary<string, Hardware>> Get()
        {
            ICache cache = this.GetCacheContext();

            if ((await cache.HashLengthAsync(this.HashSetKey)) > 0)
            {
                var cachedItems = await cache.HashGetAllAsync<Hardware[]>(this.HashSetKey);
                var flatDict = cachedItems
                    .SelectMany(kv => kv.Value.Select(hw => new KeyValuePair<string, Hardware>(kv.Key, hw)))
                    .ToDictionary(kv => kv.Key, kv => kv.Value);
                return flatDict;
            }
            else
            {
                var db = this.dbContext as EpmDbContext;
                var brands = db.Brand.ToList();

                var entities = await this.GetEntities(this.GetDbContext())
                    .Where(x => x.ActiveStatus == EEntityActiveStatus.Active)
                    .ToListAsync();

                var dictHardwares = entities
                    .GroupBy(x => new { x.Key, BrandKey = brands.Find(b => b.Id == x.BrandId)?.Key })
                    .ToDictionary(
                        group => $"{group.Key.Key}!{group.Key.BrandKey}",
                        group =>
                        {
                            var h = group.First();

                            return new Hardware
                            {
                                Key = h.Key,
                                BrandId = h.BrandId,
                                OsfKey = h.OsfKey,
                                ActivationFee = h.ActivationFee,
                                MonthlyFee = h.MonthlyFee,
                                Sort = h.Sort,
                                HardwareOptions = h.HardwareOptions,
                                ActiveStatus = h.ActiveStatus,
                                Name = h.Name,
                                Id = h.Id
                            };
                        });

                try
                {
                    await cache.HashSetAsync(this.HashSetKey, dictHardwares);
                }
                catch (System.Exception)
                {

                    throw;
                }
                return dictHardwares;
            }
        }
    }
}
