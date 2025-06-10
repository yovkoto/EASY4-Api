namespace Light.Easy.Scim.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes
{
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.Common;

    public class UIFieldsMapItem : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public string[] UIFields { get; set; }
    }
}
