namespace Light.Easy.Store.DataAccess
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;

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
