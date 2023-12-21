namespace Light.Easy.Dsl.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Essentials.Epos.Domain.Shared;

    public interface IDslService
    {
        // Task<string> LoginCustomer(OperationContextTyped<CustomerLogin> message);
        Task<EposRequestItem> GetModelAsync(EasyOperationService service);
    }
}
