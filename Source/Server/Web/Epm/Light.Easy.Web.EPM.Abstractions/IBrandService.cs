namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.EPM.Domain;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IBrandService : IReadWriteService<Brand>
    {
        //Task<dynamic> Export(string key);
        Task<List<BrandEPM>> Export();
    }
}
