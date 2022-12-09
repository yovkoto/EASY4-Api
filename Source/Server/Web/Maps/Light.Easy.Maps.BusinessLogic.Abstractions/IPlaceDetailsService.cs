namespace Light.Easy.Maps.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Shared.Models;
    using System.Threading.Tasks;

    public interface IPlaceDetailsService
    {
        Task<Address> FindDetails(string placeId);
    }
}
