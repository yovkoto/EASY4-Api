namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common.Enumerations;

    public class AvailabilityRulesRow : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public AvailabilityRulesRowTypes RowType {get; set;}
        public string[] Values { get; set; }

        public int ColumnCount => Values.Length;
    }
}
