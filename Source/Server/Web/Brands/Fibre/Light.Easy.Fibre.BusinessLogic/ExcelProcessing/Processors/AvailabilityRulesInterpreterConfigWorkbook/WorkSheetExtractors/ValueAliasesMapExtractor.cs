namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.WorkSheetExtractors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class ValueAliasesMapExtractor
    {
        private const int masterValueCellIndex = DataExtraction.RowTitleCellIndex + 1;

        private ValueAlias ExtractSingle(PreProcessedExcelRow row)
        {
            var masterValue = row.Cells[masterValueCellIndex].TextValue;

            var result = new ValueAlias()
            {
                MasterValue = masterValue
            };

            return result;
        }

        public ValueAliasesMap ExtractValueAliasesMap(PreProcessedExcelSheet sourceWorkSheet)
        {
            var extracted =
                DataExtraction.ExtractFromWorksheet(
                                                                    sourceWorkSheet,
                                                                    ExtractSingle,
                                                                    (item, title) =>
                                                                    { item.AliasValue = title; }
                                                                );

            var result = new ValueAliasesMap();
            result.AliasValuesToMasterValues = extracted.ToDictionary(item => item.AliasValue, item => item);

            return result;
        }
    }
}
