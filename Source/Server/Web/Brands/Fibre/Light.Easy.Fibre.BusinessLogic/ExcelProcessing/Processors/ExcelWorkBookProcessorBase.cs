namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors
{
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class ExcelWorkBookProcessorBase
    {
        public PreProcessedExcelWorkBook sourceWorkBook { get; }

        public void DeDuplicate(PreProcessedExcelSheet sheet)
        {
            var uniqueRows
                            = sheet
                                .Rows
                                .DistinctBy(x => x.Cells.First().TextValue)
                                .ToList();

            sheet.Rows = uniqueRows;
        }

        public void DeDuplicate()
        {
            foreach (var workSheet in sourceWorkBook.PreProcessedSheets)
            {
                DeDuplicate(workSheet);
            }
        }

        public ExcelWorkBookProcessorBase(PreProcessedExcelWorkBook sourceWorkBook)
        {
            this.sourceWorkBook = sourceWorkBook;
        }

    }
}
