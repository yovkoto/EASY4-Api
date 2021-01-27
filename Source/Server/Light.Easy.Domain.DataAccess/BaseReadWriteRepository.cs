namespace Light.Easy.Domain.DataAccess
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public abstract class BaseReadWriteRepository<TEntity, TKey> : EntityFrameworkReadWriteRepository<TEntity, TKey, DbContext>, IReadWriteQueryableRepository<TEntity, TKey>
        where TEntity : class
        where TKey : IComparable
    {
        private readonly DbContext _context;

        public BaseReadWriteRepository(DbContext context) : base()
        {
            _context = context ?? throw new ArgumentNullException("context");
        }

        protected override DbSet<TEntity> GetEntities(DbContext context) => context.Set<TEntity>();

        protected override DbContext GetDbContext()
        {
            return this._context;
        }

        public override IQueryable<TEntity> Query()
            => this.GetEntities(GetDbContext()).AsQueryable();

        public override void RemoveRange(IEnumerable<TEntity> entities)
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
