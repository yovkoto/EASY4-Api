namespace Light.Easy.Shop.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Shop.Abstractions;
    using Light.Easy.Shop.Domain;
    using Microsoft.EntityFrameworkCore;

    public class OrderProductRepository : EntityFrameworkReadWriteRepository<OrderProduct, DbContext>, IOrderProductRepository
    {
        private readonly DbContext dbContext;

        public OrderProductRepository(ShopDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}