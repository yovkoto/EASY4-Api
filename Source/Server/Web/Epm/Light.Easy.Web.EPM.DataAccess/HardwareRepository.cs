namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;

    public class HardwareRepository : BaseKeyableActiveRedisReadWriteRepo<Hardware, string, DbContext>, IHardwareRepository
    {
        private readonly DbContext dbContext;
        private readonly ICache cache;

        public HardwareRepository(EpmDbContext dbContext, ICache cache)
            : base()
        {
            this.dbContext = dbContext;
            this.cache = cache;
        }

        protected override DbContext GetDbContext() => this.dbContext;

        protected override ICache GetCacheContext() => this.cache;
    }
}
