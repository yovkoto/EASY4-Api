namespace Light.Easy.Domain.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Threading.Tasks;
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
        private readonly IHttpContextAccessor httpContext;
        private readonly string username;

        /// <summary>
        /// Initializes a new instance of the <see cref="EntityFrameworkReadWriteRepository{TEntity, TContext}"/> class.
        /// </summary>
        public EntityFrameworkReadWriteRepository()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EntityFrameworkReadWriteRepository{TEntity, TContext}"/> class.
        /// </summary>
        /// <param name="httpContext">the current httpContext needed to extract the username.</param>
        public EntityFrameworkReadWriteRepository(IHttpContextAccessor httpContext)
        {
            this.httpContext = httpContext;

            if (this.httpContext != null && this.httpContext.HttpContext != null)
            {
                EasyPrincipal pc = EasyPrincipal.FromContext(this.httpContext.HttpContext);

                if (pc != null)
                {
                    this.username = pc.Username;
                }
            }
        }

        /// <inheritdoc/>
        public virtual async Task<TEntity> Add(TEntity entity)
        {
            var dbContext = this.GetDbContext();
            this.GetEntities(dbContext).Add(entity);

            await dbContext.SaveChangesAsync();

            return entity;
        }

        /// <inheritdoc/>
        public virtual async Task Manipulate<TKey>(TKey id, Func<TEntity, bool> apply)
        {
            if (apply == null)
            {
                throw new ArgumentNullException("Apply can not be null.");
            }

            var dbContext = this.GetDbContext();

            var entity = Activator.CreateInstance<TEntity>();

            dbContext.Attach(entity);

            typeof(TEntity).GetProperty("Id")?.SetValue(entity, id); // Assuming "Id" is the key property

            if (apply(entity))
            {
                dbContext.Entry(entity).State = EntityState.Modified;

                await dbContext.SaveChangesAsync();
            }
        }

        /// <inheritdoc/>
        public virtual async Task<IEnumerable<TEntity>> AddRange(IEnumerable<TEntity> entities)
        {
            var dbContext = this.GetDbContext();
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

        /// <inheritdoc/>
        public virtual void ClearChangeTracker()
        {
            this.GetDbContext().ChangeTracker.Clear();
        }

        /// <inheritdoc/>
        public virtual async Task Update(TEntity entity)
        {
            var dbContext = this.GetDbContext();
            dbContext.Attach(entity).State = EntityState.Modified;
            await dbContext.SaveChangesAsync();
        }

        /// <inheritdoc/>
        public virtual async Task UpdateRange(IEnumerable<TEntity> entities)
        {
            var dbContext = this.GetDbContext();
            foreach (var entity in entities)
            {
                dbContext.Attach(entity).State = EntityState.Modified;
            }
            await dbContext.SaveChangesAsync();
        }

        public virtual void Modified(object entity)
        {
            var dbContext = this.GetDbContext();
            dbContext.Attach(entity).State = EntityState.Modified;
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
