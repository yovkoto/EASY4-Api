namespace Light.Easy.Domain.DataAccess.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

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
        Task<IEnumerable<TEntity>> Get();

        /// <summary>
        /// Get the <typeparamref name="TEntity"/> by the given <paramref name="key"/> parameter.
        /// </summary>
        /// <param name="keyValues">The <typeparamref name="object[]"/>.</param>
        /// <returns>The <typeparamref name="TEntity"/> for the given <paramref name="key"/></returns>
        Task<TEntity> GetByKey(params object[] keyValues);

        /// <summary>
        /// Returns <see cref="IQueryable{TEntity}"/> for query the <typeparamref name="TEntity"/>s.
        /// </summary>
        /// <returns>The <typeparamref name="TEntity"/>s.</returns>
        IQueryable<TEntity> Query();
    }
}
