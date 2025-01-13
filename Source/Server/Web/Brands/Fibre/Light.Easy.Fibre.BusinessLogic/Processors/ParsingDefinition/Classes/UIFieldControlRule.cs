namespace Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition.Classes
{
    using Light.Easy.Fibre.BusinessLogic.DataExtractors;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses.Availability;

    public class UIFieldControlRule : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public DaysRestriction DaysRestriction { get; set; }
        public FieldConnection FieldConnection { get; set; }
    }
}
