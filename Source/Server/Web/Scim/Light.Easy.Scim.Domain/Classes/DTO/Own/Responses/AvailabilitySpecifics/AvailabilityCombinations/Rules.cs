namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics.AvailabilityCombinations
{
    public class Rules
    {
        public DaysRestriction DaysRestriction { get; set; }
        public VisibilityModifiers VisibilityModifiers { get; set; }
        public FieldConnection[] FieldConnections { get; set; }
    }
}
