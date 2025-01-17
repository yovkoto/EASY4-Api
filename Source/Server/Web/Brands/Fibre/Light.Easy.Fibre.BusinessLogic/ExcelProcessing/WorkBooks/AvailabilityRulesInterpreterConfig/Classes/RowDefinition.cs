namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common.Enumerations;

    public class RowDefinition : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public AvailabilityRulesRowTypes RowType { get; set; }
        public string[] AllowedValues { get; set; }
        public char[] DiscardedCharacters { get; set; }
    }
}
