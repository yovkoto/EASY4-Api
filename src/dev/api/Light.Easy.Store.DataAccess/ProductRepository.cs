namespace Light.Easy.Store.DataAccess
{
    using Light.Easy.Core.DataAccess;
    using Light.Easy.Store.DataAccess.Abstractions;
    using Light.Easy.Store.Domain;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class ProductRepository : EntityFrameworkReadRepository<Product, int, StoreDbContext>, IProductRepository
    {
        private readonly StoreDbContext dbContext;

        public ProductRepository(StoreDbContext dbContext)
            : base()
        {
            
            
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Product> GetEntities(StoreDbContext context)
        {
            return this.GetDbContext().Set<Product>();
        }

        protected override int GetKey(Product entity)
        {
            return entity.Id;
        }

        protected override StoreDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
