namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class AvailabilityRulesRowsExtractor : RowExtractorBase<AvailabilityRulesRow>
    {
        public AvailabilityRulesRowsExtractor(PreProcessedExcelSheet workSheet) : base(workSheet) { }

        protected override AvailabilityRulesRow Extract(PreProcessedExcelRow row)
        {
            var result = new AvailabilityRulesRow();

            result.Values = row.Cells.ConvertAll(cell => cell.TextValue).ToArray();

            return result;
        }

        public AvailabilityRulesRows ExtractRulesRows()
        {
            var rules = base.ExtractFromWorksheet();

            var result = new AvailabilityRulesRows()
            {
                Rows = rules,
                ColumnCount = rules.First().ColumnCount
            };

            return result;
        }
    }
}
