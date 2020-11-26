using Light.Easy.Core.DataAccess.Abstractions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace Light.Easy.Core.DataAccess
{
    /// <summary>
    /// Provides an <see cref="IReadRepository{TEntity, TKey}"/> implementation with EntityFramework data access.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TContext">The context type.</typeparam>
    public abstract class EntityFrameworkReadRepository<TEntity, TKey, TContext> : IReadRepository<TEntity, TKey>
        where TEntity : class
        where TKey : IComparable
        where TContext : DbContext
    {
        /// <summary>
        /// Returns the <see cref="DbSet{TEntity}"/> by the given <typeparamref name="TContext"/>.
        /// </summary>
        /// <param name="context">The Entity Framework context.</param>
        /// <returns>The <see cref="DbSet{TEntity}"/>.</returns>
        protected abstract DbSet<TEntity> GetEntities(TContext context);

        /// <summary>
        /// Returns the <typeparamref name="TKey"/> by the given <typeparamref name="TEntity"/>.
        /// </summary>
        /// <param name="entity">The <typeparamref name="TEntity"/>.</param>
        /// <returns>The <typeparamref name="TKey"/> of the <typeparamref name="TEntity"/>.</returns>
        protected abstract TKey GetKey(TEntity entity);

        /// <summary>
        /// Returns an initalized <typeparamref name="TContext"/>.
        /// </summary>
        /// <returns>The initalized <typeparamref name="TContext"/>.</returns>
        protected abstract TContext GetDbContext();

        /// <inheritdoc/>
        public virtual IEnumerable<TEntity> Get()
        {
            using (var dbContext = this.GetDbContext())
            {
                return this.GetQueryable(dbContext).ToArray();
            }
        }

        /// <inheritdoc/>
        public virtual TEntity GetByKey(TKey key)
        {
            using (var dbContext = this.GetDbContext())
            {
                Expression<Func<TEntity, bool>> expression = e => this.GetKey(e).CompareTo(key) == 0;

                return this.GetQueryable(dbContext).SingleOrDefault(expression.Compile());
            }
        }

        /// <inheritdoc/>
        public virtual IQueryable<TEntity> Query()
        {
            return this.GetQueryable(this.GetDbContext());
        }

        /// <inheritdoc/>
        protected virtual IQueryable<TEntity> GetQueryable(TContext context)
        {
            return this.GetEntities(context);
        }
    }
}
