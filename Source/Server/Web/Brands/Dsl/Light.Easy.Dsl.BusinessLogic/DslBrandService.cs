namespace Light.Easy.Dsl.BusinessLogic
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;

    public class DslBrandService : BaseService, IBrandContainerService
    {
        private readonly Abstractions.ICustomerService _customerService;

        public DslBrandService(Abstractions.ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task<ProcessDTO> Login(OperationContext context)
        {
            return await _customerService.LoginAsync(context);
        }
    }
}
