namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common
{
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public abstract class ExcelRowProcessor<T>
        where T : IExcelRowItem
    {
        public PreProcessedExcelSheet WorkSheet { get; }
        public PreProcessedExcelRow Row { get; }
        public string TitleCell { get; }

        protected abstract Dictionary<int, IExcelCellProcessor[]> CellIndicesToCellProcessors { get; }

        public ExcelRowProcessor(PreProcessedExcelSheet workSheet, PreProcessedExcelRow row, string titleCell)
        {
            WorkSheet = workSheet;
            Row = row;
            TitleCell = titleCell;
        }

        protected abstract T Extract();

        public T Process()
        {
            if (CellIndicesToCellProcessors != null)
            {
                foreach (var pair in CellIndicesToCellProcessors)
                {
                    var cellIndex = pair.Key;

                    if (Row.LastCellIndex >= cellIndex)
                    {
                        var processors = pair.Value;

                        foreach (var processor in processors)
                        {
                            processor.Process(Row.Cells[cellIndex]);
                        }
                    }
                }
            }

            return Extract();
        }
    }
}
