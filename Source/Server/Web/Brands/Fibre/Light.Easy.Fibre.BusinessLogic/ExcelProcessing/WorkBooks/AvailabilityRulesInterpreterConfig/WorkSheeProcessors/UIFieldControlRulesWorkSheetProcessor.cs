namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.WorkSheeProcessors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.RowProcessors;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class UIFieldControlRulesWorkSheetProcessor : ExcelWorkSheetProcessor<UIFieldControlRule>
    {
        public UIFieldControlRulesWorkSheetProcessor(PreProcessedExcelSheet workSheet) : base(workSheet) { }

        protected override ExcelRowProcessor<UIFieldControlRule> RowProcessorFactory(PreProcessedExcelSheet workSheet, PreProcessedExcelRow row, string titleCellValue)
            => new UIFieldControlRuleRowProcessor(workSheet, row, titleCellValue);

        public UIFieldControlRules ExtractUIFieldControlRules()
        {
            var result = new UIFieldControlRules();

            var extracted = ExtractFromWorksheet();

            result.RowTitlesToRules = extracted.ToDictionary(item => item.RowInfo.Title, item => item);

            return result;
        }
    }
}
