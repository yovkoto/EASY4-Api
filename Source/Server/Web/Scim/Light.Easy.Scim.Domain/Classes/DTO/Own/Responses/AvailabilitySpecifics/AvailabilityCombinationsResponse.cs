namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics
{
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics.AvailabilityCombinations;
    using System.Collections.Generic;

    public class AvailabilityCombinationsResponse
    {
        public List<AvailabilityCombination> Combinations { get; set; }
    }
}
