using System.Threading.Tasks;
using Light.Easy.Domain.Security;
using Light.Easy.Osf.Domain.Customer;

namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    public interface IOsfCustomerService
    {
        Task<CustomerResultModel> Load(string brand, OperationContext context);

        Task<object> LoadTariffTips(string brand, CustomerResultModel model, string contextDealerVoid);

    }
}
