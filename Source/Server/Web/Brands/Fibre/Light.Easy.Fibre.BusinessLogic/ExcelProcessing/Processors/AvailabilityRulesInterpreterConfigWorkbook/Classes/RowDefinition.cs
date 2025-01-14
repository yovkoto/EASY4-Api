namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;

    public class RowDefinition : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public string[] AllowedValues { get; set; }
    }
}
