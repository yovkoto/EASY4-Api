namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook.Classes;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class AvailabilityRulesRowsProcessor : ExcelWorkBookProcessorBase
    {
        public AvailabilityRulesRowsProcessor(PreProcessedExcelWorkBook sourceWorkBook)
            : base(sourceWorkBook) { }

        private void ValidateStructure(AvailabilityRulesRows rules)
        {
            var rows = rules.Rows;

            //All rows should have the same amount of cells.
            var expectedCellCount = rows.First().Values.Length;

            var rowCount = rows.Count;

            for (var i = 1; i < rowCount; i++)
            {
                var row = rows[i];
                var currentCellCount = row.Values.Length;

                if (currentCellCount != expectedCellCount)
                {
                    throw new ExcelProcessingException($"Deviation in cell count for row {i} ({currentCellCount}), expected {expectedCellCount} cells for every row.");
                }
            }
        }

        public AvailabilityRulesRows Process()
        {
            DeDuplicate();

            var sourceWorkSheet = sourceWorkBook.PreProcessedSheets.First();

            var dataExtractor = new AvailabilityRulesRowsExtractor(sourceWorkSheet);
            var result = dataExtractor.ExtractRulesRows();            

            ValidateStructure(result);

            return result;
        }
    }
}
