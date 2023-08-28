namespace Light.Easy.Web.Vf.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;

    public class VfBrandService : IBrandContainerService
    {

        public VfBrandService() { }

        public Task<ContractDTO> ConfirmAsync(OperationContext context) => throw new NotImplementedException();

        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotImplementedException();

        public Task<BrandDTO> GetPortfolioAsync(OperationContext context) => throw new NotImplementedException();

        public Task<OrderDTO> InitiateAsync(OperationContext context) => throw new NotImplementedException();
    }
}
