using System;
using System.Collections.Generic;
using System.Linq;

namespace Light.Easy.Core.DataAccess.Abstractions
{
    /// <summary>
    /// Defines methods for a read only data access layer repository.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    public interface IReadRepository<TEntity>
    {
        /// <summary>
        /// Returns all <typeparamref name="TEntity"/>s.
        /// </summary>
        /// <returns>All <typeparamref name="TEntity"/>s.</returns>
        IEnumerable<TEntity> Get();

        /// <summary>
        /// Returns <see cref="IQueryable{TEntity}"/> for query the <typeparamref name="TEntity"/>s.
        /// </summary>
        /// <returns>The <typeparamref name="TEntity"/>s.</returns>
        IQueryable<TEntity> Query();
    }

    /// <summary>
    /// Defines methods for a read only data access layer repository.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <typeparam name="TKey">The key type</typeparam>
    public interface IReadRepository<TEntity, TKey>
    {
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
        TEntity GetByKey(TKey key);

        /// <summary>
        /// Returns <see cref="IQueryable{TEntity}"/> for query the <typeparamref name="TEntity"/>s.
        /// </summary>
        /// <returns>The <typeparamref name="TEntity"/>s.</returns>
        IQueryable<TEntity> Query();
    }
}
