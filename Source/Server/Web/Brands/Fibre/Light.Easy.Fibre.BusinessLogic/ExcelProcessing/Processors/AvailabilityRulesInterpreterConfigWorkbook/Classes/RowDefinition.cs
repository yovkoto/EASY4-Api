namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common.Enumerations;

    public class RowDefinition : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public AvailabilityRulesRowTypes RowType { get; set; }
        public string[] AllowedValues { get; set; }
        public char[] DiscardedCharacters { get; set; }
    }
}
