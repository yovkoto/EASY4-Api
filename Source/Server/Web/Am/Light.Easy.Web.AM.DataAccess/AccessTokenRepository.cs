namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;

    public class AccessTokenRepository : EntityFrameworkReadWriteRepository<AccessToken, DbContext>, IAccessTokenRepository
    {
        private readonly DbContext dbContext;

        public AccessTokenRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
