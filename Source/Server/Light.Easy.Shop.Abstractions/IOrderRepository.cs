namespace Light.Easy.Shop.Abstractions
{
    using System.Security.Principal;
    using System.Threading.Tasks;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.Domain.Filter;

    public interface IOrderRepository : IReadWriteRepository<Order>
    {
        Task<OrderFilterResponse> Filter(IPrincipal principal, OrderFilterCriteria model);
    }
}
