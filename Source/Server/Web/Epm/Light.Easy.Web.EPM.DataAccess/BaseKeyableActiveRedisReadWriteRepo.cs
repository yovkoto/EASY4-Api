namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Core.Cache.DataAccess;
    using Light.Easy.Core.Cache.DataAccess.Abstractions;
    using Light.Easy.Domain.Data.Base;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public abstract class BaseKeyableActiveRedisReadWriteRepo<TEntity, TKey, TContext> : RedisReadWriteRepository<TEntity, TContext>, IReadWriteRepository<TEntity>
        where TEntity : class, IKeyable<TKey>, IActivatable
        where TContext : DbContext
        where TKey : IComparable<TKey>
    {
        public virtual new async Task<IEnumerable<TEntity>> Get() => (await base.Get()).Where(x => x.ActiveStatus == EEntityActiveStatus.Active);

        public override async Task<TEntity> GetByKey(params object[] keyValues)
        {
            var cache = this.GetCacheContext();
            var keyNormalized = string.Join("_", keyValues);
            var obj = await cache.HashGetAsync<TEntity>(this.HashSetKey, keyNormalized);
            if (obj == null)
            {
                obj = this.Query().FirstOrDefault(x => x.Key.Equals(keyNormalized));
                if (obj != null)
                {
                    await cache.HashSetAsync(this.HashSetKey, this.GetEntityCacheKey(obj), obj);
                    await cache.UpdateExpiryAsync(this.HashSetKey, (int)(DateTime.Today.AddHours(24) - DateTime.Now).TotalMinutes);
                }
            }

            return obj;
        }

        protected override string GetEntityCacheKey(TEntity entity) => entity?.Key.ToString();
    }
}
