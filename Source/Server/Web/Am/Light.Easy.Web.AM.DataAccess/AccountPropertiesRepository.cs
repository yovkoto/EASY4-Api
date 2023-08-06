namespace Light.Easy.Web.Am.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.AspNetCore.Http;
    using Microsoft.EntityFrameworkCore;

    public class AccountPropertiesRepository : EntityFrameworkReadWriteRepository<AccountProperties, DbContext>, IAccountPropertiesRepository
    {
        private readonly DbContext dbContext;

        public AccountPropertiesRepository(AmDbContext dbContext, IHttpContextAccessor httpContext)
            : base(httpContext) => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
