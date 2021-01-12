namespace Light.Easy.Store.DataAccess
{
    using Core.DataAccess;
    using DataAccess.Abstractions;
    using Domain;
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
            return entity.Id;
        }

        protected override StoreDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
