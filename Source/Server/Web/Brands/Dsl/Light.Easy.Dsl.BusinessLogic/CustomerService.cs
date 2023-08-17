namespace Light.Easy.Dsl.BusinessLogic
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Dsl.BusinessLogic.Abstractions;
    using Light.Easy.Models.DTO.Booking;

    public class CustomerService : BaseService, ICustomerService
    {
        public Task<ProcessDTO> LoginAsync(OperationContext context) =>
            this.GetCustomerAsync(context);

        public Task<ProcessDTO> GetCustomerAsync(OperationContext operation)
        {
            // TODO: implement it
            return Task.FromResult(new ProcessDTO());
        }
    }
}
