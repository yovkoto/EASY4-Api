namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class ProductRepository : EntityFrameworkReadWriteRepository<Product, int, DbContext>, IProductRepository
    {
        private readonly DbContext dbContext;

        public ProductRepository(EpmDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Product> GetEntities(DbContext context)
        {
            return this.GetDbContext().Set<Product>();
        }

        protected override int GetKey(Product entity)
        {
            return entity.Id;
        }

        protected override DbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
