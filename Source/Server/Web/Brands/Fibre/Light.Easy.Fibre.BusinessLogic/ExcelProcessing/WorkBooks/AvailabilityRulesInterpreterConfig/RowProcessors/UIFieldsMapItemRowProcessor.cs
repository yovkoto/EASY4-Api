namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.RowProcessors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.CellProcessors;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System.Collections.Generic;

    public class UIFieldsMapItemRowProcessor : ExcelRowProcessor<UIFieldsMapItem>
    {
        private const int UiFieldsCellIndex = CommonRoutines.RowTitleCellIndex + 1;

        private UIFieldsMapValueProcessor uiFieldsMapValuesProcessor = new UIFieldsMapValueProcessor();

        protected override Dictionary<int, IExcelCellProcessor[]> CellIndicesToCellProcessors { get; }

        public UIFieldsMapItemRowProcessor(PreProcessedExcelSheet workSheet, PreProcessedExcelRow row, string titleCell)
            : base(workSheet, row, titleCell)
        {
            CellIndicesToCellProcessors = new Dictionary<int, IExcelCellProcessor[]>()
            {
                { UiFieldsCellIndex, new[]{ uiFieldsMapValuesProcessor } }
            };
        }

        protected override UIFieldsMapItem Extract()
        {
            var uiFieldsCellText = Row.Cells[UiFieldsCellIndex].TextValue;

            var result = new UIFieldsMapItem()
            {
                UIFields = uiFieldsMapValuesProcessor.Result?.ToArray()
            };

            return result;
        }
    }
}
