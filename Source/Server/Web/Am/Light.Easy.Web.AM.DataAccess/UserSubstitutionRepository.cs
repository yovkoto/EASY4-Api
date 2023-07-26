namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;

    public class UserSubstitutionRepository : EntityFrameworkReadWriteRepository<UserSubstitution, DbContext>, IUserSubstitutionRepository
    {
        private readonly DbContext dbContext;

        public UserSubstitutionRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
