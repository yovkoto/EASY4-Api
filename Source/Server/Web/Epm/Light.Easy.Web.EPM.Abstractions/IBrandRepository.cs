namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;

    public interface IBrandRepository : IReadWriteRepository<Brand>
    {
        List<Hardware> GetHardware(int brandId);

        List<Option> GetOptions(int brandId);

        DbSet<ProductHardware> GetProductHardware();

        DbSet<OptionMap> GetMaps();

        DbSet<OptionExclude> GetExcludes();
    }
}
