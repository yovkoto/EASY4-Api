namespace Light.Easy.Web.Am.DataAccess
{
    using Light.Easy.Domain.Data;
    using System.Linq;
    using Light.Easy.Domain.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.Domain;
    using System.Threading.Tasks;

    public class AccountRepository : EntityFrameworkReadWriteRepository<Account, DbContext>, IAccountRepository
    {
        private readonly DbContext dbContext;

        public AccountRepository(AmDbContext dbContext) : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;

        public async Task<AccountProperties> GetProperties(string key) => await ((AmDbContext)this.dbContext).AccountProperties
                .Where(x => x.Id == key)
                .FirstOrDefaultAsync();
    }
}
