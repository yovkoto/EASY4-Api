namespace Light.Easy.Maps.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Maps.Domain.Messaging;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IPlaceSearchService
    {
        Task<List<Address>> FindAddress(AutocompleteRequest autocompleteRequest);
    }
}
