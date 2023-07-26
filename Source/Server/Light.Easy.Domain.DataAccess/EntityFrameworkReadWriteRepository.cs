namespace Light.Easy.Domain.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Domain.Security;
    using Microsoft.AspNetCore.Http;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Provides an <see cref="IReadWriteRepository{TEntity}"/> implementation with EntityFramework data access.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <typeparam name="TContext">The context type.</typeparam>
    public abstract class EntityFrameworkReadWriteRepository<TEntity, TContext> : EntityFrameworkReadRepository<TEntity, TContext>, IReadWriteRepository<TEntity>
        where TEntity : class
        where TContext : DbContext
    {
        protected readonly IHttpContextAccessor httpContext;

        string Username;

        public EntityFrameworkReadWriteRepository()
        {
        }

        public EntityFrameworkReadWriteRepository(IHttpContextAccessor httpContext)
        {
            this.httpContext = httpContext;

            EasyPrincipal pc = EasyPrincipal.FromContext(this.httpContext.HttpContext);

            if (pc != null)
            {
                this.Username = pc.Username;
            }
        }

        /// <inheritdoc/>
        public virtual async Task<TEntity> Add(TEntity entity)
        {
            var dbContext = this.GetDbContext();

            this.ApplySystem(entity);

            this.GetEntities(dbContext).Add(entity);

            await dbContext.SaveChangesAsync();

            return entity;
        }

        /// <inheritdoc/>
        public virtual async Task<IEnumerable<TEntity>> AddRange(IEnumerable<TEntity> entities)
        {
            var dbContext = this.GetDbContext();

            this.ApplySystem(entities);

            this.GetEntities(dbContext).AddRange(entities);

            await dbContext.SaveChangesAsync();

            return entities;
        }

        /// <inheritdoc/>
        public virtual async Task Clear()
        {
            var dbContext = this.GetDbContext();
            var dbSet = this.GetEntities(dbContext);
            dbSet.RemoveRange(dbSet);
            await dbContext.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public virtual async Task Remove(TEntity entity)
        {
            var dbContext = this.GetDbContext();

            this.GetEntities(dbContext).Remove(entity);

            await dbContext.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public virtual async Task RemoveRange(IEnumerable<TEntity> entities)
        {
            var dbContext = this.GetDbContext();

            this.GetEntities(dbContext).RemoveRange(entities);

            await dbContext.SaveChangesAsync();
        }

        public virtual void ClearChangeTracker()
        {
            this.GetDbContext().ChangeTracker.Clear();
        }

        /// <inheritdoc/>
        public virtual async Task Update(TEntity entity)
        {
            var dbContext = this.GetDbContext();

            this.ApplySystem(entity);

            dbContext.Attach(entity).State = EntityState.Modified;

            await dbContext.SaveChangesAsync();
        }

        void ApplySystem(IEnumerable<TEntity> entities)
        {
            if (entities != null)
            {
                foreach (var e in entities)
                {
                    this.ApplySystem(e);
                }
            }
        }

        void ApplySystem(TEntity entity)
        {
            if (entity == null)
            {
                return;
            }

            if (entity is IEntityAuto)
            {
                (entity as IEntityAuto).Changed = DateTime.Now;

                if (!string.IsNullOrEmpty(this.Username))
                {
                    (entity as IEntityChangedBy).ChangedBy = this.Username;
                }
            }

            if (entity is IEntityChanged || entity is IEntityAuto)
            {
                (entity as IEntityChanged).Changed = DateTime.Now;
            }

            if (!string.IsNullOrEmpty(this.Username) && entity is IEntityChangedBy)
            {
                (entity as IEntityChangedBy).ChangedBy = this.Username;
            }
        }

        public async Task Update(TEntity originalEntity, TEntity newEntity, Type modelType)
        {
            var dbContext = this.GetDbContext();

            foreach (var prop in modelType.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.Instance))
            {
                var newValueInfo = newEntity.GetType().GetProperty(prop.Name);
                if (newValueInfo == null)
                {
                    continue;
                }

                var newValue = newValueInfo.GetValue(newEntity);
                if (newValue != null)
                {
                    dbContext.Entry(originalEntity).Property(prop.Name).CurrentValue = newValue;
                }
            }

            dbContext.Update(originalEntity);

            await dbContext.SaveChangesAsync();
        }
    }
}
