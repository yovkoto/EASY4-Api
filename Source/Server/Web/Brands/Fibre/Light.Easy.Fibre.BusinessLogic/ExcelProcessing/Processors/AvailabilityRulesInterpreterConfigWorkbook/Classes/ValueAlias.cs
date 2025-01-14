namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;

    public class ValueAlias : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public string AliasValue { get; set; }
        public string MasterValue { get; set; }
    }
}
