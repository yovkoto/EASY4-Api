using Light.Easy.Maps.Domain.Messaging;

namespace Light.Easy.Maps.BusinessLogic.Models.Responses.Json
{
    public class AutocompleteJsonResponse : BaseGoogleJsonResponse
    {
        public AutocompletePrediction[] Predictions { get; set; }
    }
}
