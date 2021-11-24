namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;

    public interface IBrandRepository : IReadWriteRepository<Brand>
    {
        DbSet<ProductHardware> GetProductHardware();

        DbSet<OptionMap> GetMaps();

        DbSet<OptionExclude> GetExcludes();
    }
}
