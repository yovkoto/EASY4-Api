using Light.Easy.Core.DataAccess.Abstractions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Light.Easy.Core.DataAccess
{
    public abstract class BaseReadWriteRepository<TEntity, TKey> : EntityFrameworkReadWriteRepository<TEntity, TKey, DbContext>, IReadWriteQueryableRepository<TEntity, TKey>
        where TEntity : class
        where TKey : IComparable
    {
        private DbContext _context;

        public BaseReadWriteRepository(DbContext context) : base()
        {
            if (context == null)
            {
                throw new ArgumentNullException("context");
            }

            _context = context;
        }

        protected override DbSet<TEntity> GetEntities(DbContext context) => context.Set<TEntity>();

        protected override DbContext GetDbContext()
        {
            return this._context;
        }

        public IQueryable<TEntity> Query()
        {
            return GetEntities(GetDbContext()).AsQueryable();
        }

        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            if (entities != null)
            {
                foreach (var entity in entities)
                {
                    var db = GetDbContext();
                    GetEntities(db).Remove(entity);
                    db.SaveChanges();
                }
            }
        }
    }
}
