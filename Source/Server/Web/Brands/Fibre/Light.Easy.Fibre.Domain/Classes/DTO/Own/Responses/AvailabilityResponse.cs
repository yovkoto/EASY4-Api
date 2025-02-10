namespace Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses
{
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilityCombinations;

    public class AvailabilityResponse : AvailabilityResponseRaw
    {
        public AvailabilityCombination AvailabilityCombination { get; set; }
    }
}
