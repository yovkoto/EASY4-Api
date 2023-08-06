namespace Light.Easy.Web.Am.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;

    public class AccountEposRepository : EntityFrameworkReadWriteRepository<AccountEposConfig, DbContext>, IAccountEposRepository
    {
        private readonly DbContext dbContext;

        public AccountEposRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
