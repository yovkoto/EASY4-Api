namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;

    public class AvailabilityRulesRow : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public string[] Values { get; set; }
    }
}
