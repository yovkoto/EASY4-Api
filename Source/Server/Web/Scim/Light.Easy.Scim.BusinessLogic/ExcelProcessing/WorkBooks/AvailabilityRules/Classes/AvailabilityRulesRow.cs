namespace Light.Easy.Scim.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules.Classes
{
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.Common.Enumerations;

    public class AvailabilityRulesRow : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public AvailabilityRulesRowTypes RowType { get; set; }
        public string[] Values { get; set; }

        public int ColumnCount => Values.Length;
    }
}
