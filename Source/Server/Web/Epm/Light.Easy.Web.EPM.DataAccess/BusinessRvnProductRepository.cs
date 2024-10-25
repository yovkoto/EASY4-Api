namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.EPM.Abstractions;
    using Microsoft.EntityFrameworkCore;

    public class BusinessRvnProductRepository : EntityFrameworkReadWriteRepository<BusinessRvnProduct, DbContext>, IBusinessRvnProductRepository
    {
        private readonly DbContext dbContext;

        public BusinessRvnProductRepository(EpmDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        protected override DbContext GetDbContext() => this.dbContext;
    }
}