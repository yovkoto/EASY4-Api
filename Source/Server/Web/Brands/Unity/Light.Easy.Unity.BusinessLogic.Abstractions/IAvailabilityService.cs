namespace Light.Easy.Unity.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;

    public interface IAvailabilityService
    {
        Task GetAvailabilityAsync(string city, string zip, string street);
    }
}
