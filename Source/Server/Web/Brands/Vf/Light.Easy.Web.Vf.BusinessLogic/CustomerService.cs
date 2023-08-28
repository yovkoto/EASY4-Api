namespace Light.Easy.Web.Vf.BusinessLogic
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Vf.Domain.Model;
    using MassTransit;
    using Newtonsoft.Json.Linq;

    public class CustomerService : BaseService, Easy.Vf.BusinessLogic.Abstractions.ICustomerService
    {
        public CustomerService(
            IBrandApiService brandApiService,
            IBookingService bookingService,
            ICache cache,
            IBus bus)
            : base(brandApiService, bookingService, cache, bus)
        {
        }

        public Task<ProcessDTO> GetCustomerAsync(OperationContext operation) => throw new System.NotImplementedException();

        public async Task<AuthToken> GetToken(OperationContext context, bool forceNew) =>
            await this.tokenRepository.Get(context, true);
    }
}
