namespace Light.Easy.Core.Cache.DataAccess
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Core.Cache.DataAccess.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using Newtonsoft.Json;

    public abstract class RedisReadRepository<TEntity, TContext> : Domain.DataAccess.EntityFrameworkReadRepository<TEntity, TContext>, IReadRepository<TEntity>
        where TEntity : class
        where TContext : DbContext
    {
        public new virtual IQueryable<TEntity> Query()
        {
            ICache cache = this.GetCacheContext();
            IQueryable<TEntity> objs = null;

            if (cache.HashLengthAsync(this.HashSetKey).Result > 0)
            {
                objs = (cache.HashGetAllAsync<TEntity>(this.HashSetKey).Result)?.Values.AsQueryable();
            }
            else
            {
                objs = base.Query();
                var dictForCache = objs.ToDictionary(k => this.GetEntityCacheKey(k), v => v);
                cache.HashSetAsync(this.HashSetKey, dictForCache).Wait();
            }

            return objs;
        }

        public new virtual IEnumerable<TEntity> Get() => this.Query().AsEnumerable();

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

        public virtual string HashSetKey => typeof(TEntity).Name;

        public virtual object Serialize(TEntity obj) => JsonConvert.SerializeObject(obj);

        public virtual TEntity Deserialize(object obj) => JsonConvert.DeserializeObject<TEntity>(obj.ToString());
    }
}
