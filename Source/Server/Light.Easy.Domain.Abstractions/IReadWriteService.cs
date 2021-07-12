namespace Light.Easy.Domain.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines methods for a read write business logic layer service.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    public interface IReadWriteService<TEntity> : IReadService<TEntity>
    {
        /// <summary>
        /// Adds an <typeparamref name="TEntity"/> to the <see cref="IReadWriteService{TEntity, TKey}"/>.
        /// </summary>
        /// <param name="entity">The <typeparamref name="TEntity"/> to  add to the <see cref="IReadWriteService{TEntity, TKey}"/></param>
        /// <returns>The added <typeparamref name="TEntity"/>.</returns>
        TEntity Add(TEntity entity);

        /// <summary>
        /// Adds <typeparamref name="TEntity"/>s to the <see cref="IReadWriteService{TEntity, TKey}"/>.
        /// </summary>
        /// <param name="entities">The <typeparamref name="TEntity"/>s to add to the <see cref="IReadWriteService{TEntity, TKey}"/>.</param>
        /// <returns>The added <typeparamref name="TEntity"/>s.</returns>
        IEnumerable<TEntity> AddRange(IEnumerable<TEntity> entities);

        /// <summary>
        /// Update an <typeparamref name="TEntity"/> to the <see cref="IReadWriteService{TEntity, TKey}"/>.
        /// </summary>
        /// <param name="entity">The <typeparamref name="TEntity"/> to update to the <see cref="IReadWriteService{TEntity, TKey}"/>.</param>
        /// <returns>The updated <typeparamref name="TEntity"/></returns>
        TEntity Update(TEntity entity);

        /// <summary>
        /// Removes an <typeparamref name="TEntity"/>s from the <see cref="IReadWriteService{TEntity, TKey}"/>.
        /// </summary>
        void Clear();

        /// <summary>
        /// Remove a <typeparamref name="TEntity"/> from the <see cref="IReadWriteService{TEntity, TKey}"/>.
        /// </summary>
        /// <param name="entity">The <typeparamref name="TEntity"/> to remove from the <see cref="IReadWriteService{TEntity, TKey}"/>.</param>
        void Remove(TEntity entity);
    }

    /// <summary>
    /// Defines methods for a read write business logic layer service.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <typeparam name="TKey">The key type</typeparam>
    public interface IReadWriteService<TEntity, TKey> : IReadService<TEntity, TKey>
    {
        /// <summary>
        /// Adds an <typeparamref name="TEntity"/> to the <see cref="IReadWriteService{TEntity, TKey}"/>.
        /// </summary>
        /// <param name="entity">The <typeparamref name="TEntity"/> to  add to the <see cref="IReadWriteService{TEntity, TKey}"/></param>
        /// <returns>The added <typeparamref name="TEntity"/>.</returns>
        Task Add(TEntity entity);

        /// <summary>
        /// Adds <typeparamref name="TEntity"/>s to the <see cref="IReadWriteService{TEntity, TKey}"/>.
        /// </summary>
        /// <param name="entities">The <typeparamref name="TEntity"/>s to add to the <see cref="IReadWriteService{TEntity, TKey}"/>.</param>
        /// <returns>The added <typeparamref name="TEntity"/>s.</returns>
        IEnumerable<TEntity> AddRange(IEnumerable<TEntity> entities);

        /// <summary>
        /// Update an <typeparamref name="TEntity"/> to the <see cref="IReadWriteService{TEntity, TKey}"/>.
        /// </summary>
        /// <param name="entity">The <typeparamref name="TEntity"/> to update to the <see cref="IReadWriteService{TEntity, TKey}"/>.</param>
        /// <returns>The updated <typeparamref name="TEntity"/></returns>
        Task Update(TEntity entity);

        /// <summary>
        /// Removes an <typeparamref name="TEntity"/>s from the <see cref="IReadWriteService{TEntity, TKey}"/>.
        /// </summary>
        void Clear();

        /// <summary>
        /// Remove a <typeparamref name="TEntity"/> from the <see cref="IReadWriteService{TEntity, TKey}"/>.
        /// </summary>
        /// <param name="entity">The <typeparamref name="TEntity"/> to remove from the <see cref="IReadWriteService{TEntity, TKey}"/>.</param>
        Task Remove(TEntity entity);

        /// <summary>
        /// Remove a <typeparamref name="TEntity"/> from the <see cref="IReadWriteService{TEntity, TKey}"/> by the given <typeparamref name="TKey"/>.
        /// </summary>
        /// <param name="key">The <typeparamref name="TKey"/> from the <typeparamref name="TEntity"/>.</param>
        Task RemoveByKey(TKey key);
    }
}
