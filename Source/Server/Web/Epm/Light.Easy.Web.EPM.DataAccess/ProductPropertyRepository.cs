namespace Light.Easy.Web.EPM.DataAccess
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.EPM.Abstractions;
    using Microsoft.EntityFrameworkCore;

    public class ProductPropertyRepository : EntityFrameworkReadWriteRepository<ProductProperty, DbContext>, IProductPropertyRepository
    {
        private readonly DbContext dbContext;

        public ProductPropertyRepository(EpmDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public ProductProperty Deserialize(object serialized) => throw new NotImplementedException();

        public Task<ProductProperty> GetCachedAsync(string key) => throw new NotImplementedException();

        public object Serialize(ProductProperty obj) => throw new NotImplementedException();

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
