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
                var db = this.dbContext as EpmDbContext;
                var brands = db.Brand.ToList();

                var entities = await this.GetEntities(this.GetDbContext())
                    .Where(x => x.ActiveStatus == EEntityActiveStatus.Active)
                    .ToListAsync();

                var dictOption = entities
                     .GroupBy(x => x.BrandId)
                     .ToDictionary(
                         group => brands.Find(b => b.Id == group.Key).Key,
                         group => group.ToList());

                try
                {
                    await cache.HashSetAsync(this.HashSetKey, dictOption);
                }
                catch (System.Exception)
                {

                    throw;
                }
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

        public override async Task<Option> Add(Option entity)
        {
            var dbContext = this.GetDbContext();
            this.GetEntities(dbContext).Add(entity);

            await dbContext.SaveChangesAsync();

            //await this.GetCacheContext().HashSetAsync(this.HashSetKey, this.GetEntityCacheKey(entity), entity);

            return entity;
        }

        public override async Task Update(Option entity)
        {
            var dbContext = this.GetDbContext();
            dbContext.Attach(entity).State = EntityState.Modified;
            await dbContext.SaveChangesAsync();
        }

        public override async Task Remove(Option entity)
        {
            var dbContext = this.GetDbContext();
            this.GetEntities(dbContext).Remove(entity);
            await dbContext.SaveChangesAsync();
        }

        public override async Task<IEnumerable<Option>> AddRange(IEnumerable<Option> entities)
        {
            var dbContext = this.GetDbContext();
            this.GetEntities(dbContext).AddRange(entities);
            await dbContext.SaveChangesAsync();

            return entities;
        }

        public override async Task RemoveRange(IEnumerable<Option> entities)
        {
            var dbContext = this.GetDbContext();
            this.GetEntities(dbContext).RemoveRange(entities);
            await dbContext.SaveChangesAsync();
        }

        protected override DbContext GetDbContext() => this.dbContext;

        protected override ICache GetCacheContext() => this.cache;
    }
}
