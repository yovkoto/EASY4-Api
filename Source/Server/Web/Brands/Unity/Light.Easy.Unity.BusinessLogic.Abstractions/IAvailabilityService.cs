namespace Light.Easy.Unity.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Messaging.Responses;
    using System.Threading.Tasks;

    public interface IAvailabilityService
    {
        Task<AvailabilityBrand> GetAvailabilityAsync(string city, string zip, string street);
    }
}
