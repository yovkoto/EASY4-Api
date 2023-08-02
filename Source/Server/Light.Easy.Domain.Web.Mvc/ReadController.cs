namespace Light.Easy.Domain.Web.Mvc
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Provides an <see cref="ReadController{TEntity}"/> implementation with an underlying <see cref="IReadService{TEntity}"/> for business logic layer.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    public abstract class ReadController<TEntity, TKey> : EasyBaseController
        where TEntity : class
        where TKey : IComparable<TKey>
    {
        protected readonly IReadService<TEntity> readService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReadController{TEntity}"/> class.
        /// Initalizes a new instance of <see cref="ReadController{TEntity}"/> class.
        /// </summary>
        /// <param name="readService">The <see cref="IReadService{TEntity}"/> which is used for business logic layer.</param>        
        public ReadController(IReadService<TEntity> readService)
        {
            this.readService = readService;
        }

        /// <summary>
        /// Returns all <typeparamref name="TEntity"/>s.
        /// </summary>
        /// <returns>All <typeparamref name="TEntity"/>s.</returns>
        [HttpGet]
        public virtual async Task<IEnumerable<TEntity>> Get()
        {
            return await this.readService.Get();
        }

        [HttpGet("{id}")]
        public virtual async Task<TEntity> Get(TKey id)
        {
            return await this.readService.GetByKey(id);
        }
    }
}
