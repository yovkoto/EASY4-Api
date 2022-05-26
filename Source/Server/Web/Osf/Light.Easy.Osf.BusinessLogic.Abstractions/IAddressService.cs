namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.AddressModels;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface IAddressService
    {
        Task<ApiResponse> GetAddress(AddressRequestModel model, string sharedUrl);
        Task<ApiResponse> GetCity(AddressRequestModel model);
    }
}
