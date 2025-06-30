namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.EPM.Abstractions;

    public class BusinessRvnRepository : EntityFrameworkReadRepository<BusinessRvn, EpmDbContext>, IBusinessRvnRepository
    {
        private readonly EpmDbContext dbContext;

        public BusinessRvnRepository(EpmDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        protected override EpmDbContext GetDbContext() => this.dbContext;
    }
}