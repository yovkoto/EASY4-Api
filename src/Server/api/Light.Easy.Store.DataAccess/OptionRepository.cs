namespace Light.Easy.Store.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Store.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class OptionRepository : EntityFrameworkReadRepository<Option, int, StoreDbContext>, IOptionRepository
    {
        private readonly StoreDbContext dbContext;

        public OptionRepository(StoreDbContext dbContext)
            : base()
        {


            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Option> GetEntities(StoreDbContext context)
        {
            return this.GetDbContext().Set<Option>();
        }

        protected override int GetKey(Option entity)
        {
            return entity.Id;
        }

        protected override StoreDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
