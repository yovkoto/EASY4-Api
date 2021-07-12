namespace Light.Easy.Domain.DataAccess
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    /// <summary>
    /// Provides an <see cref="IReadWriteRepository{TEntity, TKey}"/> implementation with EntityFramework data access.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TContext">The context type.</typeparam>
    public abstract class EntityFrameworkReadWriteRepository<TEntity, TKey, TContext> : EntityFrameworkReadRepository<TEntity, TKey, TContext>, IReadWriteRepository<TEntity, TKey>
        where TEntity : class
        where TKey : IComparable
        where TContext : DbContext
    {
        /// <inheritdoc/>
        public virtual async Task Add(TEntity entity)
        {
            var dbContext = this.GetDbContext();
            this.GetEntities(dbContext).Add(entity);

            await this.Save(entity);
        }

        /// <inheritdoc/>
        public virtual IEnumerable<TEntity> AddRange(IEnumerable<TEntity> entities)
        {
            using var dbContext = this.GetDbContext();
            this.GetEntities(dbContext).AddRange(entities);
            dbContext.SaveChanges();

            return entities;
        }

        /// <inheritdoc/>
        public virtual void Clear()
        {
            using var dbContext = this.GetDbContext();
            var dbSet = this.GetEntities(dbContext);
            dbSet.RemoveRange(dbSet);
            dbContext.SaveChanges();
        }

        /// <inheritdoc/>
        public virtual async Task Remove(TEntity entity)
        {
            using var dbContext = this.GetDbContext();
            this.GetEntities(dbContext).Remove(entity);

            await this.Save(entity);
        }

        /// <inheritdoc/>
        public virtual void RemoveRange(IEnumerable<TEntity> entities)
        {
            using var dbContext = this.GetDbContext();
            this.GetEntities(dbContext).RemoveRange(entities);

            dbContext.SaveChanges();
        }

        public virtual async Task Save(TEntity entity)
        {
            var dbContext = this.GetDbContext();

            await dbContext.SaveChangesAsync();
        }

        public virtual void Flush()
        {
            this.GetDbContext().ChangeTracker.Clear();
        }

        /// <inheritdoc/>
        public virtual async Task Update(TEntity entity)
        {
            var dbContext = this.GetDbContext();
            dbContext.Attach(entity).State = EntityState.Modified;

            await this.Save(entity);
        }
    }
}
