namespace Light.Easy.Dsl.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using Light.Easy.Models.DTO.Booking;

    public interface IDslService
    {
        //Task<string> LoginCustomer(OperationContextTyped<CustomerLogin> message);

        Task<EposRequestItem> GetModelAsync(EEposRequestType type, EasyOperationService service);
    }
}
