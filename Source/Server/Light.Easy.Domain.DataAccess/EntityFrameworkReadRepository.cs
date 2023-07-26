namespace Light.Easy.Domain.DataAccess
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;


    /// <summary>
    /// Provides an <see cref="IReadRepository{TEntity, TKey}"/> implementation with EntityFramework data access.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TContext">The context type.</typeparam>
    public abstract class EntityFrameworkReadRepository<TEntity, TContext> : IReadRepository<TEntity>
        where TEntity : class
        where TContext : DbContext
    {
        /// <summary>
        /// Returns the <see cref="DbSet{TEntity}"/> by the given <typeparamref name="TContext"/>.
        /// </summary>
        /// <param name="context">The Entity Framework context.</param>
        /// <returns>The <see cref="DbSet{TEntity}"/>.</returns>
        protected DbSet<TEntity> GetEntities(TContext context) => context.Set<TEntity>();

        /// <summary>
        /// Returns an initalized <typeparamref name="TContext"/>.
        /// </summary>
        /// <returns>The initalized <typeparamref name="TContext"/>.</returns>
        protected abstract TContext GetDbContext();

        /// <inheritdoc/>
        public virtual async Task<IEnumerable<TEntity>> Get() => await this.GetEntities(this.GetDbContext()).ToListAsync();

        /// <inheritdoc/>
        public virtual async Task<TEntity> GetByKey(params object[] keyValues) => await this.GetEntities(this.GetDbContext()).FindAsync(keyValues);

        /// <inheritdoc/>
        public virtual IQueryable<TEntity> Query() => this.GetEntities(this.GetDbContext()).AsQueryable();
    }
}
