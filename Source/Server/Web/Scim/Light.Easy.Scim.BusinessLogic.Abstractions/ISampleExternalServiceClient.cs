namespace Light.Easy.Scim.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Scim.Domain.Classes.DTO.External.Responses;

    public interface ISampleExternalServiceClient : IBrandContainerService
    {
        Task<AvailabilityResponseRaw> GetAvailabilityAsync(OperationContext operation);
    }
}
