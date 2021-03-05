namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.JsonExportModels.Cable;
    using Light.Easy.Osf.Domain.JsonExportModels.Fixed;
    using Light.Easy.Osf.Domain.JsonExportModels.Mobile;

    public interface IJsonDataService
    {
        Task<FixedExportCatalogResponseModel> GetFixed();

        Task<CableExportCatalogResponseModel> GetCable();

        Task<MobileExportCatalogResponseModel> GetMobile();
    }
}
