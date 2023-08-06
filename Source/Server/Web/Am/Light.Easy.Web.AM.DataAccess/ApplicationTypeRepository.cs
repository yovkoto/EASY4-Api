namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Light.Easy.Web.Am.Abstractions;

    public class ApplicationTypeRepository : EntityFrameworkReadWriteRepository<ApplicationType, DbContext>, IApplicationTypeRepository
    {
        private readonly DbContext dbContext;

        public ApplicationTypeRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
