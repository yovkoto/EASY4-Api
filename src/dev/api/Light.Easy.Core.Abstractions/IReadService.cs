using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Light.Easy.Core.Abstractions
{
    /// <summary>
    /// Defines methods for a read only business logic layer service.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    public interface IReadService<TEntity>
    {
        /// <summary>
        /// Returns all <typeparamref name="TEntity"/>s.
        /// </summary>
        /// <returns>All <typeparamref name="TEntity"/>s.</returns>
        IEnumerable<TEntity> Get();
    }

    /// <summary>
    /// Defines methods for a read only business logic layer service.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <typeparam name="TKey">The key type</typeparam>
    public interface IReadService<TEntity, TKey>
    {
        Task<IQueryable<TEntity>> All();

        /// <summary>
        /// Returns all <typeparamref name="TEntity"/>s.
        /// </summary>
        /// <returns>All <typeparamref name="TEntity"/>s.</returns>
        IEnumerable<TEntity> Get();

        /// <summary>
        /// Get the <typeparamref name="TEntity"/> by the given <paramref name="key"/> parameter.
        /// </summary>
        /// <param name="key">The <typeparamref name="TKey"/>.</param>
        /// <returns>The <typeparamref name="TEntity"/> for the given <paramref name="key"/></returns>
        TEntity GetById(TKey key);

        TEntity GetByKey(string key);
    }
}
