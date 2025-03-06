namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics.AvailabilityCombinations;
    using Light.Easy.Fibre.Domain.Enumerations;

    public class UIFieldControlRule : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public UIFieldVisibilityTypes VisibilityType { get; set; }
        public DaysRestriction DaysRestriction { get; set; }
        public FieldConnection FieldConnection { get; set; }
        public VisibilityModifiers VisibilityModifiers { get; set; }
    }
}
