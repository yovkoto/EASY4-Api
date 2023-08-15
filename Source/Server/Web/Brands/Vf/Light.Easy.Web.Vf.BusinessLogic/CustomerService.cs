namespace Light.Easy.Web.Vf.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using MassTransit;

    public class CustomerService : BaseService, Easy.Vf.BusinessLogic.Abstractions.ICustomerService
    {
        public Task<ProcessDTO> LoginAsync(OperationContext context) =>
            this.GetCustomerAsync(context);

        public async Task<ProcessDTO> GetCustomerAsync(OperationContext operation)
        {
            return new ProcessDTO();
        }

        public Task<CustomerContractCancellationDTO> GetCustomerContractsAsync(OperationContext operation) => throw new NotImplementedException();
    }
}
