namespace Light.Easy.Dsl.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using System.Threading.Tasks;

    public interface IDslService
    {
        //Task<string> LoginCustomer(OperationContextTyped<CustomerLogin> message);

        Task<EposRequestItem> GetModelAsync(EEposRequestType type, EasyOperationService service);
    }
}
