namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.WorkSheeProcessors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.RowProcessors;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class ValueAliasesMapWorkSheetProcessor : ExcelWorkSheetProcessor<ValueAlias>
    {
        public ValueAliasesMapWorkSheetProcessor(PreProcessedExcelSheet workSheet) : base(workSheet) { }

        protected override ExcelRowProcessor<ValueAlias> RowProcessorFactory(PreProcessedExcelSheet workSheet, PreProcessedExcelRow row, string titleCellValue)
            => new ValueAliasRowProcessor(workSheet, row, titleCellValue);

        public ValueAliasesMap ExtractValueAliasesMap()
        {
            var extracted = ExtractFromWorksheet();

            var result = new ValueAliasesMap();
            result.AliasValuesToMasterValues = extracted.ToDictionary(item => item.AliasValue, item => item);

            return result;
        }

    }
}
