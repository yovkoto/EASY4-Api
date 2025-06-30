namespace Light.Easy.Web.EPM.DataAccess
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.EPM.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;

    public class BrandRepository : EntityFrameworkReadWriteRepository<Brand, DbContext>, IBrandRepository
    {
        private readonly DbContext dbContext;

        public BrandRepository(EpmDbContext dbContext)
            : base() => this.dbContext = dbContext;

        public DbSet<ProductHardware> GetProductHardware() => this.GetDbContext().Set<ProductHardware>();

        public List<Hardware> GetHardware(int brandId) => this.GetDbContext().Set<Hardware>().Where(x => x.BrandId == brandId).ToList();

        public List<Option> GetOptions(int brandId) => this.GetDbContext().Set<Option>().Where(x => x.BrandId == brandId).ToList();

        public DbSet<OptionMap> GetMaps() => this.GetDbContext().Set<OptionMap>();

        public DbSet<OptionExclude> GetExcludes() => this.GetDbContext().Set<OptionExclude>();

        protected override DbContext GetDbContext() => this.dbContext;
    }
}
