namespace Light.Easy.Web.Vf.BusinessLogic
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;

    public class VfBrandService : BaseService, IBrandContainerService
    {
        private readonly Easy.Vf.BusinessLogic.Abstractions.ICustomerService customerService;

        public VfBrandService(Easy.Vf.BusinessLogic.Abstractions.ICustomerService customerService)
        {
            this.customerService = customerService;
        }

        public async Task<ProcessDTO> Login(OperationContext context)
        {
            return await this.customerService.LoginAsync(context);
        }

        public Task<ContractDTO> ConfirmAsync(OperationContext context) => throw new NotImplementedException();

        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotImplementedException();

        public Task<BrandDTO> GetPortfolioAsync(OperationContext context) => throw new NotImplementedException();

        public Task<OrderDTO> InitiateAsync(OperationContext context) => throw new NotImplementedException();
    }
}
