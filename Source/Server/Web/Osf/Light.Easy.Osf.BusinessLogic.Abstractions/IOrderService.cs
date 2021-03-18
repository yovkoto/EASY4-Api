namespace Light.Easy.Osf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Security;
    using System.Threading.Tasks;

    public interface IOrderService
    {
        Task<bool> MakeOrder(OperationContext context);
    }
}
