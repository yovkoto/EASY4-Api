namespace Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilityCombinations
{
    public class Rules
    {
        public DaysRestriction DaysRestriction { get; set; }
        public VisibilityModifiers VisibilityModifiers { get; set; }
        public FieldConnection[] FieldConnections { get; set; }
    }
}
