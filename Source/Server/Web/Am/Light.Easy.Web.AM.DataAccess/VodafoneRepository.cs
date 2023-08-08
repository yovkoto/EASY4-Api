namespace Light.Easy.Web.AM.DataAccess
{
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Web.AM.Abstractions;
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;

    public class VodafoneRepository : EntityFrameworkReadWriteRepository<VodafoneController, DbContext>, IVodafoneRepository
    {
        private readonly DbContext dbContext;

        public VodafoneRepository(AmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
