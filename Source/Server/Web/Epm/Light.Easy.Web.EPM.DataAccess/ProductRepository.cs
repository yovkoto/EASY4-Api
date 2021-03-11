namespace Light.Easy.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class ProductRepository : EntityFrameworkReadRepository<Product, int, EpmDbContext>, IProductRepository
    {
        private readonly EpmDbContext dbContext;

        public ProductRepository(EpmDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Product> GetEntities(EpmDbContext context)
        {
            return this.GetDbContext().Set<Product>();
        }

        protected override int GetKey(Product entity)
        {
            return entity.id;
        }

        protected override EpmDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
