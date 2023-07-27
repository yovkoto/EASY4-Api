namespace Light.Easy.Web.Vf.BusinessLogic
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Vf.BusinessLogic.Abstractions;
    using System.Threading.Tasks;

    public class CustomerService : BaseService, ICustomerService
    {
        public Task<ProcessDTO> LoginAsync(OperationContext context) =>
            this.GetCustomerAsync(context);

        public async Task<ProcessDTO> GetCustomerAsync(OperationContext operation)
        {
            return new ProcessDTO();
        }
    }
}
