namespace Light.Easy.Maps.BusinessLogic.Abstractions
{
    using Light.Easy.Maps.Domain.Messaging;
    using Light.Easy.Maps.Domain.Messaging.PlaceSearch;
    using System.Threading.Tasks;

    public interface IPlaceSearchService
    {
        Task<FindPlaceResponse> FindAddress(AutocompleteRequest autocompleteRequest);
    }
}
