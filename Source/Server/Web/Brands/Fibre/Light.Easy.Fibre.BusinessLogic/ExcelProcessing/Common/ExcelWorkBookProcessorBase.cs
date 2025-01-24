namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common
{
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public abstract class ExcelWorkBookProcessorBase<T>
        where T : ProcessedWorkbookBase, new()
    {
        public PreProcessedExcelWorkBook sourceWorkBook { get; }

        public List<string> Warnings { get; }
            = new List<string>();

        public T Result { get; private set; }
            = new T();

        public ExcelWorkBookProcessorBase(PreProcessedExcelWorkBook sourceWorkBook)
        {
            this.sourceWorkBook = sourceWorkBook;
        }

        protected void DeDuplicate(PreProcessedExcelSheet sheet)
        {
            var uniqueRows
                            = sheet
                                .Rows
                                .DistinctBy(x => x.TitleCell.TextValue)
                                .ToList();

            if (uniqueRows.Count != sheet.Rows.Count)
            {
                foreach (var uniqueRow in uniqueRows)
                {
                    var titleCellText = uniqueRow.TitleCell.TextValue;

                    var rowsByTitleCells = sheet
                                            .Rows
                                            .Where(x => x.TitleCell.TextValue.Equals(titleCellText, StringComparison.OrdinalIgnoreCase))
                                            .ToArray();

                    var count = rowsByTitleCells.Length;

                    const int masterRowIndex = 0;
                    const int firstDuplicateIndex = masterRowIndex + 1;

                    if (count > 1)
                    {
                        var masterRow = rowsByTitleCells[masterRowIndex];

                        for (var i = firstDuplicateIndex; i < count; i++)
                        {
                            var duplicateRow = rowsByTitleCells[i];

                            for (var j = 0; j < masterRow.Cells.Count; j++)
                            {
                                var masterCell = masterRow.Cells[j];
                                var duplicateCell = duplicateRow.Cells[j];

                                var masterCellText = masterCell.TextValue;
                                var duplicateCellText = duplicateCell.TextValue;

                                if (!CommonRoutines.AreSimilar(duplicateCellText, masterCellText, normalizeComparedTo: true))
                                {
                                    throw new ExcelCellProcessingException($"Duplicate row for \"{titleCellText}\" has a different value from \"{masterCellText}\"", duplicateCell);
                                }
                            }
                        }

                        AddWarning($"Identified {count} duplicate row(s) for \"{titleCellText}\".");
                    }
                }
            }

            sheet.Rows = uniqueRows;
        }

        protected void AddWarning(string text)
        {
            Warnings.Add(text);
        }

        protected void DeDuplicate()
        {
            foreach (var workSheet in sourceWorkBook.PreProcessedSheets)
            {
                DeDuplicate(workSheet);
            }
        }

        protected virtual void BeforeProcess()
        {
            DeDuplicate();
        }

        protected abstract T InternalProcess();

        protected abstract void ValidateResult();

        protected virtual void AfterProcess()
        {
            Result.Warnings.AddRange(Warnings);
        }

        public T Process()
        {
            BeforeProcess();

            Result = InternalProcess();

            ValidateResult();

            AfterProcess();

            return Result;
        }
    }
}
