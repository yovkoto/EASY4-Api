namespace Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition.Classes
{
    using Light.Easy.Fibre.BusinessLogic.DataExtractors;

    public class UIFieldsMapItem : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public string[] UIFields { get; set; }
    }
}
