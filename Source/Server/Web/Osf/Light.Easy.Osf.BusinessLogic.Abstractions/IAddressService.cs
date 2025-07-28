namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Osf.Domain.AddressModels;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System.Threading.Tasks;

    public interface IAddressService
    {
        Task<ApiResponse> GetAddress(AddressRequestModel model, string sharedUrl);

        Task<ApiResponse> GetCity(AddressRequestModel model);
    }
}
