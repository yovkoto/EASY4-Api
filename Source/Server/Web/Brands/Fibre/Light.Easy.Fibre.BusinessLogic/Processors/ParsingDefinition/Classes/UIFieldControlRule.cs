namespace Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition.Classes
{
    using Light.Easy.Fibre.Domain.DTO.Responses.Availability;

    public class UIFieldControlRule
    {
        public string Title { get; set; }
        public DaysRestriction DaysRestriction { get; set; }
        public FieldConnection FieldConnection { get; set; }
    }
}
