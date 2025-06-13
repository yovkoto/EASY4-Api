namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics
{
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics.AvailabilityCombinations;
    using System.Collections.Generic;

    public class Specifics
    {
        public AvailabilityCombination AvailabilityCombination { get; set; }
        public List<Product> Products { get; set; }
    }
}
