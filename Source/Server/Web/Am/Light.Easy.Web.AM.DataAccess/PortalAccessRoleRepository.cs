namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.EntityFrameworkCore;

    public class PortalAccessRoleRepository : EntityFrameworkReadWriteRepository<PortalAccessRoles, DbContext>, IPortalAccessRoleRepository
    {
        private readonly DbContext dbContext;

        public PortalAccessRoleRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
