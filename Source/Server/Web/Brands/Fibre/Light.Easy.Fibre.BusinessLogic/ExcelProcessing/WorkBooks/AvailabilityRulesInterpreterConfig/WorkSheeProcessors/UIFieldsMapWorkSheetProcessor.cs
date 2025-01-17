namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.WorkSheeProcessors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.RowProcessors;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class UIFieldsMapWorkSheetProcessor : ExcelWorkSheetProcessor<UIFieldsMapItem>
    {
        public UIFieldsMapWorkSheetProcessor(PreProcessedExcelSheet workSheet) : base(workSheet) { }

        protected override ExcelRowProcessor<UIFieldsMapItem> RowProcessorFactory(PreProcessedExcelSheet workSheet, PreProcessedExcelRow row, string titleCell)
            => new UIFieldsMapItemRowProcessor(workSheet, row, titleCell);

        public UIFieldsMap ExtractUIFieldsMap()
        {
            var result = new UIFieldsMap();

            var extracted = ExtractFromWorksheet();

            result.RowTitlesToUIFields = extracted.ToDictionary(item => item.RowInfo.Title, item => item);

            return result;
        }
    }
}
