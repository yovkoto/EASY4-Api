namespace Light.Easy.Tivano.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;

    public interface ITivanoBrandServiceClient : IBrandContainerService
    {
        Task<AvailabilityResponseRaw> GetAvailabilityAsync(OperationContext operation);
    }
}
