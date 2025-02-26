namespace Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics
{
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics.AvailabilityCombinations;

    public class Specifics
    {
        public AvailabilityCombination AvailabilityCombination { get; set; }
        public List<ProductDependencies> ProductDependencies { get; set; }
    }
}
