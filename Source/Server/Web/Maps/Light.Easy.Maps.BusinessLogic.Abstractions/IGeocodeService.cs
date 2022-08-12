namespace Light.Easy.Maps.BusinessLogic.Abstractions
{
    using Light.Easy.Maps.Domain.Messaging;
    using System.Threading.Tasks;

    public interface IGeocodeService
    {
        Task<GeocodeResponse> GeocodeAddress(IGeocodeRequestMessage address);
    }
}
