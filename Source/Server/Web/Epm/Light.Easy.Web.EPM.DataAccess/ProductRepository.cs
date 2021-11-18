namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;

    public class ProductRepository : EntityFrameworkReadWriteRepository<Product, DbContext>, IProductRepository
    {
        private readonly DbContext dbContext;

        public ProductRepository(EpmDbContext dbContext) : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
