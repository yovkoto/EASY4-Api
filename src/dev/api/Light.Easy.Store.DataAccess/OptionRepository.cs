using Light.Easy.Core.DataAccess;
using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Domain;
using Microsoft.EntityFrameworkCore;
using System;

namespace Light.Easy.Store.DataAccess
{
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
            return entity.id;
        }

        protected override StoreDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
