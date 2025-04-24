namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.EPM.Domain;

    public interface IBrandService : IReadWriteService<Brand>
    {
        // Task<dynamic> Export(string key);
        Task<List<BrandEPM>> Export();

        string GetConnection();
    }
}
