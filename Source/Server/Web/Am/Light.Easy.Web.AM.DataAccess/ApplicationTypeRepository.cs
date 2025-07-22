namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using System.Threading.Tasks;

    public class ApplicationTypeRepository : EntityFrameworkReadWriteRepository<ApplicationType, DbContext>, IApplicationTypeRepository
    {
        private readonly DbContext dbContext;

        public ApplicationTypeRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        public async Task<ApplicationType> GetApplicationByAppKey(string key)
        {
            AmDbContext dbContext = this.dbContext as AmDbContext;

            return await dbContext.ApplicationTypes.Include(x => x.AccessTokens).FirstOrDefaultAsync(x => x.Key == key);
        }

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
