namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules.Classes;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class AvailabilityRulesWorkBookProcessor : ExcelWorkBookProcessorBase
    {
        public AvailabilityRulesWorkBookProcessor(PreProcessedExcelWorkBook sourceWorkBook)
            : base(sourceWorkBook) { }

        private void ValidateStructure(AvailabilityRules rules)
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
                    throw new ExcelRowProcessingException($"Deviation in cell count, found {currentCellCount} cells, expected {expectedCellCount} cells for every row.", row.RowInfo.Row);
                }
            }
        }

        public AvailabilityRules Process()
        {
            DeDuplicate();

            var sourceWorkSheet = sourceWorkBook.PreProcessedSheets.First();

            var dataExtractor = new WorkSheetProcessor(sourceWorkSheet);
            var result = dataExtractor.ExtractRulesRows();

            ValidateStructure(result);

            return result;
        }
    }
}
