namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common
{
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System.Runtime.CompilerServices;

    public abstract class ExcelWorkSheetProcessor<T>
            where T : IExcelRowItem
    {
        public PreProcessedExcelSheet SourceWorkSheet { get; }
        public List<string> RowTitles { get; private set; }

        private int duplicatesCount = 0;

        public ExcelWorkSheetProcessor(PreProcessedExcelSheet workSheet)
        {
            SourceWorkSheet = workSheet;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ValidateForDuplication(PreProcessedExcelRow row, string title)
        {
            // Handle duplicates. Identical duplicate rows are allowed (the duplicates are discarded),
            // however, encountering different rows with the same title cell should throw an error.

            if (RowTitles.Any(x => string.Equals(title, x, StringComparison.InvariantCultureIgnoreCase)))
            {
                var existingRow
                    = SourceWorkSheet.Rows.First(x => string.Equals(title, x.Cells[CommonRoutines.RowTitleCellIndex].TextValue, StringComparison.InvariantCultureIgnoreCase));

                var existingCellCount = existingRow.Cells.Count;

                var currentCellCount = row.Cells.Count;
                var isDuplicate = existingCellCount == row.Cells.Count;

                var errorText = string.Empty;

                if (isDuplicate)
                {
                    for (var i = 0; i < existingCellCount; i++)
                    {
                        var currentCellText = row.Cells[i].TextValue;
                        var existingCellText = existingRow.Cells[i].TextValue;

                        if (!CommonRoutines.AreSimilar(currentCellText, existingCellText))
                        {
                            isDuplicate = false;
                            errorText = $"Value {currentCellText} is different from {existingCellText}.";
                            break;
                        }
                    }
                }
                else
                {
                    errorText = $"Different cell counts: {currentCellCount} vs {existingCellCount}.";
                }

                if (!isDuplicate)
                {
                    throw new ExcelRowProcessingException($"Duplicate row title \"{title}\": {errorText}", row);
                }
            }
        }

        private void ValidateStructure(PreProcessedExcelSheet sourceWorkSheet, int maxMandatoryCellIndex)
        {
            RowTitles = new List<string>();

            foreach (var row in sourceWorkSheet.Rows)
            {
                var titleCell = row.Cells[CommonRoutines.RowTitleCellIndex];

                var title = titleCell.TextValue;

                ValidateForDuplication(row, title);

                var lastCellIndex = row.LastCellIndex;

                if (lastCellIndex < maxMandatoryCellIndex)
                {
                    throw new ExcelRowProcessingException($"Not enough cells in row, identified: {lastCellIndex + 1}, needed: {maxMandatoryCellIndex + 1}", row);
                }

                RowTitles.Add(title);
            }
        }

        protected abstract ExcelRowProcessor<T> RowProcessorFactory(PreProcessedExcelSheet workSheet, PreProcessedExcelRow row, string titleCellValue);

        public List<T> ExtractFromWorksheet()
        {
            ValidateStructure(SourceWorkSheet, CommonRoutines.RowTitleCellIndex);

            var result = new List<T>();

            var rowCount = SourceWorkSheet.Rows.Count;

            for (var i = 0; i < rowCount; i++)
            {
                var row = SourceWorkSheet.Rows[i];

                var title = RowTitles[i];

                var rowProcessor = RowProcessorFactory(SourceWorkSheet, row, title);

                var item = rowProcessor.Process();

                if (item != null)
                {
                    var rowInfo = new ExcelRowInfo()
                    {
                        Row = row,
                        Index = i,
                        Title = title
                    };

                    item.RowInfo = rowInfo;

                    result.Add(item);
                }
            }
            return result;
        }
    }
}
