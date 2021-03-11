namespace Light.Easy.EPM.DataAccess
{
    using DataAccess.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;

    public class BrandRepository : EntityFrameworkReadRepository<Brand, int, EpmDbContext>, IBrandRepository
    {
        private readonly EpmDbContext dbContext;

        public BrandRepository(EpmDbContext dbContext)
            : base()
        {
            this.dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        protected override DbSet<Brand> GetEntities(EpmDbContext context)
        {
            return this.GetDbContext().Set<Brand>();
        }

        protected override int GetKey(Brand entity)
        {
            return entity.id;
        }

        protected override EpmDbContext GetDbContext()
        {
            return this.dbContext;
        }
    }
}
