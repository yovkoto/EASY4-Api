namespace Light.Easy.Domain.DataAccess.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines methods for a read write data access layer repository.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    public interface IReadWriteRepository<TEntity> : IReadRepository<TEntity>
    {
        /// <summary>
        /// Adds an <typeparamref name="TEntity"/> to the <see cref="IReadWriteRepository{TEntity}"/>.
        /// </summary>
        /// <param name="entity">The <typeparamref name="TEntity"/> to  add to the <see cref="IReadWriteRepository{TEntity}"/></param>
        /// <returns>The added <typeparamref name="TEntity"/>.</returns>
        Task<TEntity> Add(TEntity entity);

        /// <summary>
        /// Adds <typeparamref name="TEntity"/>s to the <see cref="IReadWriteRepository{TEntity}"/>.
        /// </summary>
        /// <param name="entities">The <typeparamref name="TEntity"/>s to add to the <see cref="IReadWriteRepository{TEntity}"/>.</param>
        /// <returns>The added <typeparamref name="TEntity"/>s.</returns>
        Task<IEnumerable<TEntity>> AddRange(IEnumerable<TEntity> entities);

        /// <summary>
        /// Update an <typeparamref name="TEntity"/> to the <see cref="IReadWriteRepository{TEntity}"/>.
        /// </summary>
        /// <param name="entity">The <typeparamref name="TEntity"/> to update to the <see cref="IReadWriteRepository{TEntity}"/>.</param>
        /// <returns>The updated <typeparamref name="TEntity"/></returns>
        Task Update(TEntity entity);

        Task Update(TEntity originalEntity, TEntity newEntity, Type modelType);

        Task UpdateRange(IEnumerable<TEntity> entities);

        /// <summary>
        /// Flexible way to fast update a set of properties of an entitiy.
        /// </summary>
        /// <typeparam name="TKey">Type of entity.id.</typeparam>
        /// <param name="id">The id of the entity being mondified.</param>
        /// <param name="apply">Application function.</param>
        /// <returns>Nothing.</returns>
        Task Manipulate<TKey>(TKey id, Func<TEntity, bool> apply);

        void Modified(object entity);

        void ClearChangeTracker();

        /// <summary>
        /// Removes an <typeparamref name="TEntity"/>s from the <see cref="IReadWriteRepository{TEntity}"/>.
        /// </summary>
        Task Clear();

        /// <summary>
        /// Remove a <typeparamref name="TEntity"/> from the <see cref="IReadWriteRepository{TEntity}"/>.
        /// </summary>
        /// <param name="entity">The <typeparamref name="TEntity"/> to remove from the <see cref="IReadWriteRepository{TEntity}"/>.</param>
        Task Remove(TEntity entity);

        /// <summary>
        /// Remos <typeparamref name="TEntity"/>s from the <see cref="IReadWriteRepository{TEntity}"/>.
        /// </summary>
        /// <param name="entities">The <typeparamref name="TEntity"/>s to remove from the <see cref="IReadWriteRepository{TEntity}"/>.</param>
        Task RemoveRange(IEnumerable<TEntity> entities);
    }
}
