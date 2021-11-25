namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class ProductRepository : EntityFrameworkReadWriteRepository<Product, DbContext>, IProductRepository
    {
        private readonly DbContext dbContext;

        public ProductRepository(EpmDbContext dbContext) : base() => this.dbContext = dbContext;

        public override IQueryable<Product> Query() => base.Query().Where(x => x.ActiveStatus == Domain.Data.Base.EEntityActiveStatus.Active).AsQueryable();

        public override async Task<IEnumerable<Product>> Get() => await this.Query().ToListAsync();

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
