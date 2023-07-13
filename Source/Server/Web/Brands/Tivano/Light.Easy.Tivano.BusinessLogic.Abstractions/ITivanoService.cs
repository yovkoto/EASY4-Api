namespace Light.Easy.Tivano.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Tivano.Domain.Response;

    public interface ITivanoService : IBrandContainerService
    {
        Task<AvailabilityResponseRaw> GetAvailabilityAsync(OperationContext operation);
    }
}
