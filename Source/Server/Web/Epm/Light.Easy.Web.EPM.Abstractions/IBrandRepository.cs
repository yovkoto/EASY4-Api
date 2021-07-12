namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Microsoft.EntityFrameworkCore;
    using System.Threading.Tasks;

    public interface IBrandRepository : IReadRepository<Brand, int>
    {
        DbSet<ProductHardware> GetProductHardware();

        DbSet<OptionMap> GetMaps();

        DbSet<OptionExclude> GetExcludes();

        Task Add(Brand entity);

        Task Update(Brand entity);

        Task Remove(Brand entity);
    }
}
