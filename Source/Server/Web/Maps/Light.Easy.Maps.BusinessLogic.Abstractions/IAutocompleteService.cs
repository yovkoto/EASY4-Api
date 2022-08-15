namespace Light.Easy.Maps.BusinessLogic.Abstractions
{
    using Light.Easy.Maps.Domain.Messaging;
    using System.Threading.Tasks;

    public interface IAutocompleteService
    {
        Task<AutocompleteResponse> FindAddress(AutocompleteRequest autocompleteRequest);
    }
}
