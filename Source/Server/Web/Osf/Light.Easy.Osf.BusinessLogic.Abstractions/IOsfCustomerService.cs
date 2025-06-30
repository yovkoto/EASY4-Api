namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Osf.Domain.CUS;
    using Light.Easy.Osf.Domain.Customer;
    using System.Threading.Tasks;

    public interface IOsfCustomerService
    {
        Task<CustomerResultModel> Load(string brand, OperationContext context, bool needNba = true);

        Task<CUSResponse> LoadCUS(CUSData data);
    }
}
