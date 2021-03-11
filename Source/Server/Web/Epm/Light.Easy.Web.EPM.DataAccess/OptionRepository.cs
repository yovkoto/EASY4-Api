namespace Light.Easy.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class OptionRepository : EntityFrameworkReadRepository<Option, int, EpmDbContext>, IOptionRepository
    {
        private readonly EpmDbContext dbContext;

        public OptionRepository(EpmDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Option> GetEntities(EpmDbContext context)
        {
            return this.GetDbContext().Set<Option>();
        }

        protected override int GetKey(Option entity)
        {
            return entity.id;
        }

        protected override EpmDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
