namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class BrandRepository : EntityFrameworkReadRepository<Brand, int, DbContext>, IBrandRepository
    {
        private readonly DbContext dbContext;

        public BrandRepository(DbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Brand> GetEntities(DbContext context)
        {
            return this.GetDbContext().Set<Brand>();
        }

        public DbSet<ProductHardware> GetProductHardware()
        {
            return this.GetDbContext().Set<ProductHardware>();
        }

        public DbSet<OptionMap> GetMaps()
        {
            return this.GetDbContext().Set<OptionMap>();
        }

        public DbSet<OptionExclude> GetExcludes()
        {
            return this.GetDbContext().Set<OptionExclude>();
        }

        protected override int GetKey(Brand entity)
        {
            return entity.Id;
        }

        protected override DbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
