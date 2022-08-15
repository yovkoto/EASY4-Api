namespace Light.Easy.Maps.Domain.Messaging
{
    public class AutocompleteResponse
    {
        public bool IsFound { get; set; }

        public AutocompletePrediction[] Predictions { get; set; }
    }
}
