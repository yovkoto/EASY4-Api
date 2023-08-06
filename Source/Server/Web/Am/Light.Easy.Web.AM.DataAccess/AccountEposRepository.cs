namespace Light.Easy.Web.Am.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.Domain;

    public class AccountEposRepository : EntityFrameworkReadWriteRepository<AccountEposConfig, DbContext>, IAccountEposRepository
    {
        private readonly DbContext dbContext;

        public AccountEposRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
