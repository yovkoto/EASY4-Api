using Light.Easy.Core.DataAccess;
using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Domain;
using Microsoft.EntityFrameworkCore;
using System;

namespace Light.Easy.Store.DataAccess
{
    public class BrandRepository : EntityFrameworkReadRepository<Brand, int, StoreDbContext>, IBrandRepository
    {
        private readonly StoreDbContext dbContext;

        public BrandRepository(StoreDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Brand> GetEntities(StoreDbContext context)
        {
            return this.GetDbContext().Set<Brand>();
        }

        protected override int GetKey(Brand entity)
        {
            return entity.id;
        }

        protected override StoreDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
