namespace Light.Easy.Dsl.BusinessLogic
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;

    public class DslBrandService : BaseService, IBrandContainerService
    {
        private readonly Abstractions.ICustomerService _customerService;

        public DslBrandService(Abstractions.ICustomerService customerService)
        {
            this._customerService = customerService;
        }

        public async Task<ProcessDTO> Login(OperationContext context)
        {
            return await this._customerService.LoginAsync(context);
        }

        public Task<ContractDTO> ConfirmAsync(OperationContext context) => throw new System.NotImplementedException();

        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new System.NotImplementedException();

        public Task<BrandDTO> GetPortfolioAsync(OperationContext context) => throw new System.NotImplementedException();

        public Task<OrderDTO> InitiateAsync(OperationContext context) => throw new System.NotImplementedException();
    }
}
