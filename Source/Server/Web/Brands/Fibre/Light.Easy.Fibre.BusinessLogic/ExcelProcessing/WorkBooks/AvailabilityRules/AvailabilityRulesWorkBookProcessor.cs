namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules.Classes;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class AvailabilityRulesWorkBookProcessor : ExcelWorkBookProcessorBase<AvailabilityRules>
    {
        public AvailabilityRulesWorkBookProcessor(PreProcessedExcelWorkBook sourceWorkBook)
            : base(sourceWorkBook) { }

        protected override void ValidateResult()
        {
            var rows = Result.Rows;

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

        protected override AvailabilityRules InternalProcess()
        {
            var sourceWorkSheet = sourceWorkBook.PreProcessedSheets.First();

            var dataExtractor = new WorkSheetProcessor(sourceWorkSheet);
            var result = dataExtractor.ExtractRulesRows();

            return result;
        }
    }
}
