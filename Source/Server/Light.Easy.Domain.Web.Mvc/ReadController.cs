namespace Light.Easy.Domain.Web.Mvc
{
    using Light.Easy.Domain.Abstractions;
    using Microsoft.AspNetCore.Mvc;
    using System.Collections.Generic;
<<<<<<< HEAD:Source/Server/Light.Easy.Domain.Web.Mvc/ReadController.cs
=======
    using System.Threading.Tasks;
>>>>>>> sample-saga:src/dev/api/Light.Easy.Core.Web.Mvc/ReadController.cs

    /// <summary>
    /// Provides an <see cref="ReadController{TEntity, TKey}"/> implementation with an underlying <see cref="IReadService{TEntity, TKey}"/> for business logic layer.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <typeparam name="TKey">The key type.</typeparam>
    public abstract class ReadController<TEntity, TKey> : EasyBaseController
    {
        private readonly IReadService<TEntity, TKey> readService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReadController{TEntity, TKey}"/> class.
        /// Initalizes a new instance of <see cref="ReadController{TEntity, TKey}"/> class.
        /// </summary>
        /// <param name="readService">The <see cref="IReadService{TEntity, TKey}"/> which is used for business logic layer.</param>
        public ReadController(IReadService<TEntity, TKey> readService)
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

        /// <summary>
        /// Get the <typeparamref name="TEntity"/>s by the given <paramref name="key"/> parameter.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>The <typeparamref name="TEntity"/>s for the given <paramref name="key"/></returns>
        [HttpGet("{key}")]
        public virtual async Task<TEntity> Get(TKey key)
        {
            return await this.readService.GetById(key);
        }
    }

    /// <summary>
    /// Provides an <see cref="ReadController{TEntity, TKey}"/> implementation with an underlying <see cref="IReadService{TEntity, TKey}"/> for business logic layer.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    public abstract class ReadController<TEntity> : EasyBaseController
        where TEntity : class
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
    }
}
