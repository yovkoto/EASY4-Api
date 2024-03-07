namespace Light.Easy.Web.EPM.DataAccess
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;

    public class OptionRepository : BaseKeyableActiveRedisReadWriteRepo<Option, string, DbContext>, IOptionRepository
    {
        private readonly DbContext dbContext;
        private readonly ICache cache;

        public OptionRepository(EpmDbContext dbContext, ICache cache)
            : base()
        {
            this.dbContext = dbContext;
            this.cache = cache;
        }

        public override async Task<IEnumerable<Option>> Get()
        {
            ICache cache = this.GetCacheContext();

            if ((await cache.HashLengthAsync(this.HashSetKey)) > 0)
            {
                IEnumerable<Option[]> objsFromCache = objsFromCache = (await cache.HashGetAllAsync<Option[]>(this.HashSetKey))?.Values.AsEnumerable();
                return objsFromCache.SelectMany(x => x);
            }
            else
            {
                var entities = await this.GetEntities(this.GetDbContext())
                    .Where(x => x.ActiveStatus == EEntityActiveStatus.Active)
                    .ToListAsync();

                var dictOption = entities
                     .GroupBy(x => x.BrandId.ToString())
                     .ToDictionary(
                         group => group.Key,
                         group => group.ToList());

                await cache.HashSetAsync(this.HashSetKey, dictOption);
                return entities;
            }
        }

        public override async Task<Option> GetByKey(params object[] keyValues)
        {
            var cache = this.GetCacheContext();
            var keyNormalized = string.Join("_", keyValues);

            if ((await cache.HashLengthAsync(this.HashSetKey)) > 0)
            {
                IEnumerable<Option> objsFromCache = objsFromCache = (await cache.HashGetAllAsync<Option[]>(this.HashSetKey))?.Values.AsEnumerable().SelectMany(x => x);

                return objsFromCache.FirstOrDefault(x => x.Key == keyNormalized);
            }

            var entity = await this.GetEntities(this.GetDbContext()).FindAsync(keyValues);

            // if (entity != null)
            // {
            //     await cache.HashSetAsync(this.HashSetKey, this.GetEntityCacheKey(entity), entity);
            // }
            return entity;
        }

        public override Task<Option> Add(Option entity)
        {
            return base.Add(entity);
        }

        public override Task Update(Option entity)
        {
            return base.Update(entity);
        }

        public override Task Remove(Option entity)
        {
            return base.Remove(entity);
        }

        protected override DbContext GetDbContext() => this.dbContext;

        protected override ICache GetCacheContext() => this.cache;
    }
}
