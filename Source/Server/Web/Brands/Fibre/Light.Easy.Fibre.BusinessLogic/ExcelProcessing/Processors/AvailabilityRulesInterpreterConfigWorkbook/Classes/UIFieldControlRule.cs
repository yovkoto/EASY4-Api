namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses.Availability;
    using Light.Easy.Fibre.Domain.Enumerations;

    public class UIFieldControlRule : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public UIFieldVisibilityTypes VisibilityType { get; set; }
        public DaysRestriction DaysRestriction { get; set; }
        public FieldConnection FieldConnection { get; set; }
    }
}
