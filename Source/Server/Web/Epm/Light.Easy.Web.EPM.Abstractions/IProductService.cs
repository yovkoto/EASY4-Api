namespace Light.Easy.EPM.DataAccess.Abstractions
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.EPM.Domain;
    using System.Threading.Tasks;

    public interface IProductService : IReadWriteService<Product>
    {
        Task<ProductEPM> Export(string id);
    }
}
