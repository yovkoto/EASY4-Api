namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class AvailabilityRulesRowsExtractor
    {
        private AvailabilityRulesRow ExtractSingle(PreProcessedExcelRow row)
        {
            var result = new AvailabilityRulesRow();

            result.Values = row.Cells.ConvertAll(cell => cell.TextValue).ToArray();

            return result;
        }

        public AvailabilityRulesRows ExtractRulesRows(PreProcessedExcelSheet sourceWorkSheet)
        {
            var rules = DataExtraction.ExtractFromWorksheet(sourceWorkSheet, ExtractSingle);

            var result = new AvailabilityRulesRows()
            {
                Rows = rules
            };

            return result;
        }
    }
}
