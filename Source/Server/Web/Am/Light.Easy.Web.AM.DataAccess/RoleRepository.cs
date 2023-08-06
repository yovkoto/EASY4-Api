namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Abstractions;
    using Microsoft.EntityFrameworkCore;

    public class RoleRepository : EntityFrameworkReadWriteRepository<Role, DbContext>, IRoleRepository
    {
        private readonly DbContext dbContext;

        public RoleRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
