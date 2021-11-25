namespace Light.Easy.Core.Cache.DataAccess
{
    using Light.Easy.Core.Cache.DataAccess.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public abstract class RedisReadRepository<TEntity, TContext> : Domain.DataAccess.EntityFrameworkReadRepository<TEntity, TContext>, IReadRepository<TEntity>
        where TEntity : class
        where TContext : DbContext
    {
        public virtual string HashSetKey => typeof(TEntity).Name;

        public new virtual async Task<IEnumerable<TEntity>> Get()
        {
            var cache = this.GetCacheContext();
            var objs = (await cache.HashGetAllAsync<TEntity>(this.HashSetKey))?.Values.AsEnumerable();
            if (objs == null)
            {
                objs = await base.Get();
                var dictForCache = objs.ToDictionary(k => this.GetEntityCacheKey(k), v => v);
                await cache.HashSetAsync(this.HashSetKey, dictForCache);
            }
            return objs;
        }

        public new virtual async Task<TEntity> GetByKey(params object[] keyValues)
        {
            var cache = this.GetCacheContext();
            var keyNormalized = string.Join("_", keyValues);
            var obj = await cache.HashGetAsync<TEntity>(this.HashSetKey, keyNormalized);
            if (obj == null)
            {
                obj = await base.GetByKey(keyValues);
                await cache.HashSetAsync(this.HashSetKey, this.GetEntityCacheKey(obj), obj);
            }
            return obj;
        }

        protected abstract ICache GetCacheContext();

        protected virtual string GetEntityCacheKey(TEntity entity) => entity.GetHashCode().ToString();

        public virtual object Serialize(TEntity obj) => JsonConvert.SerializeObject(obj);
        public virtual TEntity Deserialize(object obj) => JsonConvert.DeserializeObject<TEntity>(obj.ToString());
    }
}
