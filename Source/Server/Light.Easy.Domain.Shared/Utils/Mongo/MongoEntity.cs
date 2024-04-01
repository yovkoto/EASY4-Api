namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using Light.Easy.Domain.Common.Interfaces;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using System.Linq;

    /// <summary>
    /// Simple wrapper to automativaly preserve data inside mongo.
    /// </summary>
    /// <typeparam name="T">Object type to use for storage place..</typeparam>
    /// <typeparam name="TEntity">Object being wrapped.</typeparam>
    public class EntityMG<T, TEntity> : MongoBase
        where T : class, IMongoBase, new()
        where TEntity : IHasCreator, IHasId
    {
        public TEntity Current
        {
            get
            {
                return (TEntity)this.Data;
            }
        }

        public static async Task<IEnumerable<T>> ToListAsync(IMongoService mongo) => await mongo.ToListAsync<T>();

        /// <summary>
        /// Will create or update a process entity within mongo.
        /// </summary>
        /// <param name="mongo">Reference to <see cref="IMongoService"/>.</param>
        /// <param name="entity">The entity being stored.</param>
        /// <returns>An object of type <see cref="T"/>.</returns>
        public static async Task<T> AutoAsync(
            IMongoService mongo,
            TEntity entity)
        {
            try
            {
                var item = await mongo.FindAsync<T>(entity.GetId().ToString());

                if (item == null)
                {
                    item = new T()
                    {
                        Id = entity.GetId().ToString(),
                        Timestamp = System.DateTime.Now,
                        Username = entity.Creator,
                        Data = entity
                    };

                    item.Apply<T, TEntity>(item, entity);

                    await mongo.AddAsync(item);
                }
                else
                {
                    item.Data = entity;

                    await mongo.UpdateAsync(item);
                }

                return item;
            }
            catch (Exception e)
            {
                System.Diagnostics.Trace.WriteLine(e);

                throw e;
            }
        }

        public static async Task<IEnumerable<T>> FilterAsync(IMongoService mongo, string needle) => await mongo.FilterIdAsync<T>(needle);

        public static async Task UpdateAsync(IMongoService mongo, T entity) => await mongo.UpdateAsync<T>(entity);

        public static async Task<T> LoadAsync(IMongoService mongo, Guid id)
        {
            var mg = await mongo.FindAsync<T>(id.ToString());

            if (mg != null)
            {
                mg.Data = EntityMG<T, TEntity>.Extract(mg);

                return mg;
            }

            return null;
        }

        public static async Task<T> LoadAsync(IMongoService mongo, string id)
        {
            var mg = await mongo.FindAsync<T>(id);

            if (mg != null)
            {
                mg.Data = EntityMG<T, TEntity>.Extract(mg);
            }

            return mg;
        }

        public static async Task RemoveAsync(IMongoService mongo, string id) => await mongo.DeleteAsync<T>(id);

        private static TEntity Extract(T source)
        {
            if (source != null)
            {
                if (source.Data.GetType() == typeof(Newtonsoft.Json.Linq.JObject))
                {
                    source.Data = JsonConvert.DeserializeObject<TEntity>(JsonConvert.SerializeObject(source.Data));
                    return (TEntity)source.Data;
                }
                else
                {
                    return (TEntity)source.Data ?? default;
                }
            }

            return default;
        }
    }
}
