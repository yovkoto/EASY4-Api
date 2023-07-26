namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Osf.Domain.AddressModels;
    using Light.Easy.Osf.Domain.Common.Interfaces;

    public interface IAddressService
    {
        Task<ApiResponse> GetAddress(AddressRequestModel model, string sharedUrl);

        Task<ApiResponse> GetCity(AddressRequestModel model);
    }
}
