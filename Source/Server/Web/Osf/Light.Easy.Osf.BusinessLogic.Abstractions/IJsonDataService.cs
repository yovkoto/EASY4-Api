namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.JsonExportModels.Cable;
    using Light.Easy.Osf.Domain.JsonExportModels.Fixed;
    using Light.Easy.Osf.Domain.JsonExportModels.Mobile;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IPCatService
    {
        Task<FixedExportCatalogResponseModel> GetFixed();

        Task<CableExportCatalogResponseModel> GetCable();

        Task<MobileExportCatalogResponseModel> GetMobile();

        Task<IEnumerable<Domain.PCat.Product>> GetAllProducts();

        Task<Domain.PCat.Product> GetProductAsync(string sku);
    }
}
