namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.WorkSheetExtractors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class ValueAliasesMapExtractor : RowExtractorBase<ValueAlias>
    {
        private const int masterValueCellIndex = RowTitleCellIndex + 1;

        public ValueAliasesMapExtractor(PreProcessedExcelSheet workSheet)
            : base(workSheet) { }

        protected override ValueAlias Extract(PreProcessedExcelRow row)
        {
            var masterValue = row.Cells[masterValueCellIndex].TextValue;

            var result = new ValueAlias()
            {
                MasterValue = masterValue
            };

            return result;
        }

        protected override void OnTitleAcquired(ValueAlias item, string title)
        {
            item.AliasValue = title;
        }

        public ValueAliasesMap ExtractValueAliasesMap()
        {
            var extracted = base.ExtractFromWorksheet();

            var result = new ValueAliasesMap();
            result.AliasValuesToMasterValues = extracted.ToDictionary(item => item.AliasValue, item => item);

            return result;
        }
    }
}
