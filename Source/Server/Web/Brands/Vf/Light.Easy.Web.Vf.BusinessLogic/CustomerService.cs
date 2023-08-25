namespace Light.Easy.Web.Vf.BusinessLogic
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;

    public class CustomerService : BaseService, ICustomerService
    {
        public CustomerService(
            IBrandApiService brandApiService,
            IBookingService bookingService,
            ICache cache,
            IBus bus)
            : base(brandApiService, bookingService, cache, bus)
        {
        }

        public Task<ProcessDTO> LoginAsync(OperationContext operation) => this.GetCustomerAsync(operation);

        public async Task<ProcessDTO> GetCustomerAsync(OperationContext operation)
        {
            return new ProcessDTO();
        }

        public Task<CustomerContractCancellationDTO> GetCustomerContractsAsync(OperationContext operation) => throw new System.NotImplementedException();
    }
}
