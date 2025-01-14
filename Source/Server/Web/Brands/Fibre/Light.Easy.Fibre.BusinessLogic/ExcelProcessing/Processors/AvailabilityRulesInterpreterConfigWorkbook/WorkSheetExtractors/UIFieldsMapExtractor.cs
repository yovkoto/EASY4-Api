namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.WorkSheetExtractors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class UIFieldsMapExtractor
    {
        private const int uiFieldsCellIndex = DataExtraction.RowTitleCellIndex + 1;

        private UIFieldsMapItem ExtractSingle(PreProcessedExcelRow row)
        {
            var uiFieldsCellText = row.Cells[uiFieldsCellIndex].TextValue;
            var fields = uiFieldsCellText.Split(DataExtraction.MultipleValuesMarker, StringSplitOptions.RemoveEmptyEntries);

            var result = new UIFieldsMapItem()
            {
                UIFields = fields
            };

            return result;
        }

        public UIFieldsMap ExtractUIFieldsMap(PreProcessedExcelSheet sourceWorkSheet)
        {
            var result = new UIFieldsMap();

            var extracted = DataExtraction.ExtractFromWorksheet(sourceWorkSheet, ExtractSingle);

            result.RowTitlesToUIFields = extracted.ToDictionary(item => item.RowInfo.Title, item => item);

            return result;
        }
    }
}
