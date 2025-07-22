namespace Light.Easy.Fibre.BusinessLogic.Abstractions
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;
    using System.Threading.Tasks;

    public interface ITivanoBrandServiceClient : IBrandContainerService
    {
        Task<AvailabilityResponseRaw> GetAvailabilityAsync(OperationContext operation);
    }
}
