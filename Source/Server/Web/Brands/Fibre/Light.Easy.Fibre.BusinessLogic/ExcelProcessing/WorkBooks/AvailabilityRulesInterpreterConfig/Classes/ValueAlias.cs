namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;

    public class ValueAlias : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public string AliasValue { get; set; }
        public string MasterValue { get; set; }
    }
}
