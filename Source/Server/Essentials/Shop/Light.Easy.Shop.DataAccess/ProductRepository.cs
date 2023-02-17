namespace Light.Easy.Shop.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Shop.Abstractions;
    using Light.Easy.Shop.Domain;
    using Microsoft.EntityFrameworkCore;

    public class ProductRepository : EntityFrameworkReadWriteRepository<Product, DbContext>, IProductRepository
    {
        private readonly DbContext dbContext;

        public ProductRepository(ShopDbContext dbContext) : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}