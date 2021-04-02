namespace Light.Easy.Unity.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;

    public interface IAvailabilityService
    {
        Task GetAvailabilityAsync();
    }
}
