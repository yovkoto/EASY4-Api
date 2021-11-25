namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Core.Cache.DataAccess;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class OptionRepository : RedisReadWriteRepository<Option, DbContext>, IOptionRepository
    {
        private readonly DbContext dbContext;
        private readonly ICache cache;

        public OptionRepository(EpmDbContext dbContext, ICache cache) : base()
        {
            this.dbContext = dbContext;
            this.cache = cache;
        }

        public override IQueryable<Option> Query() => base.Query().Where(x => x.ActiveStatus == Domain.Data.Base.EEntityActiveStatus.Active).AsQueryable();

        public override async Task<IEnumerable<Option>> Get() => await this.Query().ToListAsync();

        protected override DbContext GetDbContext() => this.dbContext;
        protected override ICache GetCacheContext() => this.cache;
    }
}
