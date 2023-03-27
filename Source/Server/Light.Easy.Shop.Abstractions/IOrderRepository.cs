namespace Light.Easy.Shop.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.Domain.Filter;
    using System.Security.Principal;
    using System.Threading.Tasks;

    public interface IOrderRepository : IReadWriteRepository<Order>
    {
        Task<OrderFilterResponse> Filter(IPrincipal principal, OrderFilterCriteria model);
    }
}
