namespace Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition.Classes
{
    using Light.Easy.Fibre.BusinessLogic.DataExtractors;

    public class ValueAlias : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public string AliasValue { get; set; }
        public string MasterValue { get; set; }
    }
}
