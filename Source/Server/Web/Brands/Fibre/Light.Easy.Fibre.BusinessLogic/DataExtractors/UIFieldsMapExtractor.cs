namespace Light.Easy.Fibre.BusinessLogic.DataExtractors
{
    using Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition.Classes;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class UIFieldsMapExtractor
    {
        private const int uiFieldsCellIndex = DataExtraction.RowTitleCellIndex + 1;

        private UIFieldsMapItem ExtractSingle(PreProcessedExcelRow row)
        {
            var uiFieldsCellText = row.Cells[uiFieldsCellIndex].TextValue;
            var fields = uiFieldsCellText.Split(DataExtraction.MultipleValuesMarker, StringSplitOptions.RemoveEmptyEntries);

            var mapItem = new UIFieldsMapItem()
            {
                UIFields = fields
            };

            return mapItem;
        }

        public UIFieldsMap ExtractUIFieldsMap(PreProcessedExcelSheet sourceWorkSheet)
        {
            var result = new UIFieldsMap();

            var extracted = DataExtraction.ExtractFromWorksheet<UIFieldsMapItem>(sourceWorkSheet, (row) => ExtractSingle(row));

            result.RowTitlesToUIFields = extracted.ToDictionary(item => item.RowInfo.Title, item => item);

            return result;
        }
    }
}
