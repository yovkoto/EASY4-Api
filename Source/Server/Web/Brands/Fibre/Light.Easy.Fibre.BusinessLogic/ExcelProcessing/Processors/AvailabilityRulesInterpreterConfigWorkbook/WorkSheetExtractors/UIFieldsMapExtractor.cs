namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.WorkSheetExtractors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class UIFieldsMapExtractor : RowExtractorBase<UIFieldsMapItem>
    {
        private const int uiFieldsCellIndex = RowTitleCellIndex + 1;

        public UIFieldsMapExtractor(PreProcessedExcelSheet workSheet)
            : base(workSheet) { }


        protected override UIFieldsMapItem Extract(PreProcessedExcelRow row)
        {
            var uiFieldsCellText = row.Cells[uiFieldsCellIndex].TextValue;
            var fields = CommonRoutines.DeMultiplex(uiFieldsCellText);

            var result = new UIFieldsMapItem()
            {
                UIFields = fields
            };

            return result;
        }

        public UIFieldsMap ExtractUIFieldsMap()
        {
            var result = new UIFieldsMap();

            var extracted = base.ExtractFromWorksheet();

            result.RowTitlesToUIFields = extracted.ToDictionary(item => item.RowInfo.Title, item => item);

            return result;
        }
    }
}
