using Light.Easy.Core.DataAccess;
using Light.Easy.Store.DataAccess.Abstractions;
using Light.Easy.Store.Domain;
using Microsoft.EntityFrameworkCore;
using System;

namespace Light.Easy.Store.DataAccess
{
    public class HardwareRepository : EntityFrameworkReadRepository<Hardware, int, StoreDbContext>, IHardwareRepository
    {
        private readonly StoreDbContext dbContext;

        public HardwareRepository(StoreDbContext dbContext)
            : base()
        {
            
            
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Hardware> GetEntities(StoreDbContext context)
        {
            return this.GetDbContext().Set<Hardware>();
        }

        protected override int GetKey(Hardware entity)
        {
            return entity.id;
        }

        protected override StoreDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
