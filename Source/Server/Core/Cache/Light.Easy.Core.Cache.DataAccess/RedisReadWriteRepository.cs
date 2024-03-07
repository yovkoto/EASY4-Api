namespace Light.Easy.Core.Cache.DataAccess
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Core.Cache.DataAccess.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Newtonsoft.Json;

    public abstract class RedisReadWriteRepository<TEntity, TContext> : EntityFrameworkReadWriteRepository<TEntity, TContext>, IReadWriteRepository<TEntity>
        where TEntity : class
        where TContext : DbContext
    {
        public new virtual IQueryable<TEntity> Query() => base.Query();

        public new virtual async Task<IEnumerable<TEntity>> Get()
        {
            ICache cache = this.GetCacheContext();
            IEnumerable<TEntity> objs = null;

            if ((await cache.HashLengthAsync(this.HashSetKey)) > 0)
            {

                //objs = (await cache.HashGetAllOptionsAsync<TEntity>(this.HashSetKey))?.Values.AsEnumerable();

                objs = (await cache.HashGetAllAsync<TEntity>(this.HashSetKey))?.Values.AsEnumerable();

            }
            else
            {
                objs = await base.Get();

                if (objs is IEnumerable<Option> options)
                {
                    var dictOption = options
                        .GroupBy(x => x.BrandId.ToString())
                        .ToDictionary(
                            group => group.Key,
                            group => group.ToList()
                        );

                    await cache.HashSetAsync(this.HashSetKey, dictOption);
                }
                else
                {
                    var dictForCache = objs.ToDictionary(k => this.GetEntityCacheKey(k), v => v);
                    await cache.HashSetAsync(this.HashSetKey, dictForCache);
                }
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
                if (obj != null)
                {
                    await cache.HashSetAsync(this.HashSetKey, this.GetEntityCacheKey(obj), obj);
                }
            }

            return obj;
        }

        public new virtual async Task<TEntity> Add(TEntity entity)
        {
            entity = await base.Add(entity);

            await this.GetCacheContext().HashSetAsync(this.HashSetKey, this.GetEntityCacheKey(entity), entity);

            return entity;
        }

        public new virtual async Task<IEnumerable<TEntity>> AddRange(IEnumerable<TEntity> entities)
        {
            entities = await base.AddRange(entities);

            foreach (var entity in entities)
            {
                await this.GetCacheContext().HashSetAsync(this.HashSetKey, this.GetEntityCacheKey(entity), entity);
            }

            return entities;
        }

        public new virtual async Task Update(TEntity entity)
        {
            await this.GetCacheContext().HashSetAsync(this.HashSetKey, this.GetEntityCacheKey(entity), entity);
            await base.Update(entity);
        }

        public new virtual async Task Remove(TEntity entity)
        {
            await this.GetCacheContext().HashDeleteAsync(this.HashSetKey, this.GetEntityCacheKey(entity));
            await base.Remove(entity);
        }

        public new virtual async Task RemoveRange(IEnumerable<TEntity> entities)
        {
            var keys = entities.Select(x => x.GetHashCode().ToString()).Distinct().AsEnumerable();
            await this.GetCacheContext().HashDeleteAsync(this.HashSetKey, keys);
            await base.RemoveRange(entities);
        }

        public new virtual async Task Clear()
        {
            var cache = this.GetCacheContext();
            var keys = await cache.HashKeysAsync(this.HashSetKey);
            await this.GetCacheContext().HashDeleteAsync(this.HashSetKey, keys);
            await base.Clear();
        }

        protected abstract ICache GetCacheContext();

        protected virtual string GetEntityCacheKey(TEntity entity) => entity.GetHashCode().ToString();

        protected virtual string HashSetKey => ContainerContext.Current.Configuration.AppKey + ":" + typeof(TEntity).Name.ToLower();

        public virtual object Serialize(TEntity obj) => JsonConvert.SerializeObject(obj);

        public virtual TEntity Deserialize(object serialized) => JsonConvert.DeserializeObject<TEntity>(serialized.ToString());

        public async Task<TEntity> GetCachedAsync(string key) => await this.GetCacheContext().HashGetAsync<TEntity>(this.HashSetKey, key);
    }
}
