namespace Light.Easy.Domain.Web.Mvc
{
    using Light.Easy.Domain.Abstractions;
    using Microsoft.AspNetCore.Mvc;

    ///// <summary>
    ///// Provides an <see cref="ReadWriteController{TEntity, TKey}"/> implementation with an underlying <see cref="IReadWriteService{TEntity, TKey}"/> for business logic layer.
    ///// </summary>
    ///// <typeparam name="TEntity">The entity type.</typeparam>
    ///// <typeparam name="TKey">The key type.</typeparam>
    //public abstract class ReadWriteController<TEntity, TKey> : ReadController<TEntity, TKey>
    //{
    //    private readonly 
    //        IReadWriteService<TEntity, TKey> readWriteService;

    //    /// <summary>
    //    /// Initalizes a new instance of <see cref="ReadWriteController{TEntity, TKey}"/> class.
    //    /// </summary>
    //    /// <param name="readWriteService">The <see cref="IReadWriteService{TEntity, TKey}"/> which is used for business logic layer.</param>
    //    public ReadWriteController(IReadWriteService<TEntity, TKey> readWriteService)
    //        : base(readWriteService)
    //    {
    //        this.readWriteService = readWriteService;
    //    }

    //    /// <summary>
    //    /// Update an <typeparamref name="TEntity"/> to the <see cref="ReadWriteController{TEntity, TKey}"/>.
    //    /// </summary>
    //    /// <param name="entity">The <typeparamref name="TEntity"/> to update to the <see cref="ReadWriteController{TEntity, TKey}"/>.</param>
    //    /// <returns>The updated <typeparamref name="TEntity"/></returns>
    //    [HttpPost]
    //    public virtual TEntity Post([FromBody] TEntity entity)
    //    {
    //        return this.readWriteService.Update(entity);
    //    }

    //    /// <summary>
    //    /// Adds <typeparamref name="TEntity"/>s to the <see cref="ReadWriteController{TEntity, TKey}"/>.
    //    /// </summary>
    //    /// <param name="entity">The <typeparamref name="TEntity"/>s to add to the <see cref="ReadWriteController{TEntity, TKey}"/>.</param>
    //    /// <returns>The added <typeparamref name="TEntity"/>s.</returns>
    //    [HttpPut]
    //    public virtual TEntity Put([FromBody] TEntity entity)
    //    {
    //        return this.readWriteService.Add(entity);
    //    }

    //    /// <summary>
    //    /// Remove a <typeparamref name="TEntity"/> from the <see cref="ReadWriteController{TEntity, TKey}"/> by the given <typeparamref name="TKey"/>.
    //    /// </summary>
    //    /// <param name="key">The <typeparamref name="TKey"/> from the <typeparamref name="TEntity"/>.</param>
    //    [HttpDelete("{key}")]
    //    public virtual void Delete(TKey key)
    //    {
    //        this.readWriteService.RemoveByKey(key);
    //    }
    //}

    ///// <summary>
    ///// Provides an <see cref="ReadWriteController{TEntity, TKey}"/> implementation with an underlying <see cref="IReadWriteService{TEntity, TKey}"/> for business logic layer.
    ///// </summary>
    ///// <typeparam name="TEntity">The entity type.</typeparam>
    //public abstract class ReadWriteController<TEntity> : ReadController<TEntity>
    //    where TEntity : class
    //{
    //    private readonly IReadWriteService<TEntity> readWriteService;

    //    /// <summary>
    //    /// Initalizes a new instance of <see cref="ReadWriteController{TEntity}"/> class.
    //    /// </summary>
    //    /// <param name="readWriteService">The <see cref="IReadWriteService{TEntity, TKey}"/> which is used for business logic layer.</param>       
    //    public ReadWriteController(IReadWriteService<TEntity> readWriteService)
    //        : base(readWriteService)
    //    {
    //        this.readWriteService = readWriteService;
    //    }

    //    /// <summary>
    //    /// Update an <typeparamref name="TEntity"/> to the <see cref="ReadWriteController{TEntity, TKey}"/>.
    //    /// </summary>
    //    /// <param name="entity">The <typeparamref name="TEntity"/> to update to the <see cref="ReadWriteController{TEntity, TKey}"/>.</param>
    //    /// <returns>The updated <typeparamref name="TEntity"/></returns>
    //    [HttpPost]
    //    public virtual TEntity Post([FromBody] TEntity entity)
    //    {
    //        return this.readWriteService.Update(entity);
    //    }

    //    /// <summary>
    //    /// Adds <typeparamref name="TEntity"/>s to the <see cref="ReadWriteController{TEntity, TKey}"/>.
    //    /// </summary>
    //    /// <param name="entity">The <typeparamref name="TEntity"/>s to add to the <see cref="ReadWriteController{TEntity, TKey}"/>.</param>
    //    /// <returns>The added <typeparamref name="TEntity"/>s.</returns>
    //    [HttpPut]
    //    public virtual TEntity Put([FromBody] TEntity entity)
    //    {
    //        return this.readWriteService.Add(entity);
    //    }

    //    /// <summary>
    //    /// Remove a <typeparamref name="TEntity"/> from the <see cref="ReadWriteController{TEntity, TKey}"/> by the given <typeparamref name="TKey"/>.
    //    /// </summary>
    //    /// <param name="key">The <typeparamref name="TEntity"/> from the <typeparamref name="TEntity"/>.</param>
    //    [HttpDelete("{key}")]
    //    public virtual void Delete(TEntity entity)
    //    {
    //        this.readWriteService.Remove(entity);
    //    }
    //}
}
