namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;

    public class UIFieldsMapItem : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public string[] UIFields { get; set; }
    }
}
