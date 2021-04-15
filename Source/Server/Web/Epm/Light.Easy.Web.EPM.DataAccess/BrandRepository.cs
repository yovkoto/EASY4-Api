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

        public BrandRepository(EpmDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Brand> GetEntities(DbContext context)
        {
            return this.GetDbContext().Set<Brand>();
        }

        protected override int GetKey(Brand entity)
        {
            return entity.id;
        }

        protected override DbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
