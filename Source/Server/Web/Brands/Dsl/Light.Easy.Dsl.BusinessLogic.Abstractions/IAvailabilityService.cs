namespace Light.Easy.Dsl.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Messaging.Responses;

    public interface IAvailabilityService
    {
        Task<AvailabilityBrand> GetAvailabilityAsync(string city, string zip, string street);
    }
}
