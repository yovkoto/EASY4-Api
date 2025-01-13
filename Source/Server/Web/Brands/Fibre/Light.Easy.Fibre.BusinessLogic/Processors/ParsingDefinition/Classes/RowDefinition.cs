namespace Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition.Classes
{
    using Light.Easy.Fibre.BusinessLogic.DataExtractors;

    public class RowDefinition : IExcelRowItem
    {
        public ExcelRowInfo RowInfo { get; set; }
        public string[] AllowedValues { get; set; }
    }
}
