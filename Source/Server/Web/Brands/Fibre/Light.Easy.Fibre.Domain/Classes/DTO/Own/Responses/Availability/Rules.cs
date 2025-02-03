namespace Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.Availability
{
    public class Rules
    {
        public DaysRestriction DaysRestriction { get; set; }
        public VisibilityModifiers VisibilityModifiers { get; set; }
        public FieldConnection[] FieldConnections { get; set; }
    }
}
