namespace Light.Easy.Domain.Shared.Utils.Mongo
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Interfaces;

    /// <summary>
    /// Simple wrapper to automativaly preserve data inside mongo.
    /// </summary>
    /// <typeparam name="T">Object type to use for storage place..</typeparam>
    /// <typeparam name="TEntity">Object being wrapped.</typeparam>
    public class EntityMG<T, TEntity> : MongoBase
        where T : IMongoBase, new()
        where TEntity : IHasCreator, IHasId
    {
        /// <summary>
        /// Will create or update a process entity within mongo.
        /// </summary>
        /// <param name="mongo">Reference to <see cref="IMongoService"/>.</param>
        /// <param name="entity">The entity being stored.</param>
        /// <returns>An object of type <see cref="T"/>.</returns>
        public static async Task<T> AutoAsync(IMongoService mongo, TEntity entity)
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
    }
}
