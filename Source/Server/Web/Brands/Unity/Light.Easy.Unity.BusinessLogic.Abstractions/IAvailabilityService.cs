namespace Light.Easy.Unity.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;

    public interface IAvailabilityService
    {
        Task<object> GetAvailabilityAsync(string city, string zip, string street); // TODO
    }
}
