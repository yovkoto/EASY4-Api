namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common
{
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System.Runtime.CompilerServices;

    public abstract class RowExtractorBase<T>
            where T : IExcelRowItem
    {
        private const string AnyValueMarker = "*";
        private const string StructureDelimiter = "|";

        protected const int RowTitleCellIndex = 0;

        private PreProcessedExcelSheet sourceWorkSheet;
        private List<string> rowTitles;

        private int duplicatesCount = 0;

        public RowExtractorBase(PreProcessedExcelSheet workSheet)
        {
            sourceWorkSheet = workSheet;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ValidateForDuplication(PreProcessedExcelRow row, string title)
        {
            // Handle duplicates. Identical duplicate rows are allowed (the duplicates are discarded),
            // however, encountering different rows with the same title cell should throw an error.

            if (rowTitles.Any(x => string.Equals(title, x, StringComparison.InvariantCultureIgnoreCase)))
            {
                var existingRow
                    = sourceWorkSheet.Rows.First(x => string.Equals(title, x.Cells[RowTitleCellIndex].TextValue, StringComparison.InvariantCultureIgnoreCase));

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
                    throw new ExcelProcessingException($"Worksheet \"{sourceWorkSheet.Name}\", row {row.RowNumber}: Duplicate row title \"{title}\": {errorText}");
                }
            }
        }

        private void ValidateStructure(PreProcessedExcelSheet sourceWorkSheet, int maxMandatoryCellIndex)
        {
            rowTitles = new List<string>();

            foreach (var row in sourceWorkSheet.Rows)
            {
                var titleCell = row.Cells[RowTitleCellIndex];

                var title = titleCell.TextValue;

                ValidateForDuplication(row, title);

                var lastCellIndex = row.LastCellIndex;

                if (lastCellIndex < maxMandatoryCellIndex)
                {
                    throw new ExcelProcessingException($"Worksheet \"{sourceWorkSheet.Name}\": Not enough cells in row {row.RowNumber}, \"{title}\", identified: {lastCellIndex + 1}, needed: {maxMandatoryCellIndex + 1} ");
                }

                rowTitles.Add(title);
            }
        }

        protected abstract T Extract(PreProcessedExcelRow row);

        protected virtual void OnTitleAcquired(T item, string title) { }

        public List<T> ExtractFromWorksheet()
        {
            ValidateStructure(sourceWorkSheet, RowTitleCellIndex);

            var result = new List<T>();

            var rowCount = sourceWorkSheet.Rows.Count;

            for (var i = 0; i < rowCount; i++)
            {
                var row = sourceWorkSheet.Rows[i];

                var title = rowTitles[i];

                var item = Extract(row);

                if (item != null)
                {
                    var rowInfo = new ExcelRowInfo()
                    {
                        Index = i,
                        Title = title
                    };

                    item.RowInfo = rowInfo;

                    OnTitleAcquired(item, title);

                    result.Add(item);
                }
            }
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool HasSpecificValue(string value)
        {
            return
                    !(string.IsNullOrWhiteSpace(value)
                    || CommonRoutines.AreSimilar(value, AnyValueMarker));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsDelimitedStructure(string cellText)
        {
            return cellText.Contains(StructureDelimiter);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string[] ExtractDelimitedValuesFromCell(string cellText, int expectedFieldsCount)
        {
            var structured = cellText.Split(StructureDelimiter);
            var fieldsCount = structured.Length;

            if (fieldsCount != expectedFieldsCount)
            {
                throw new ExcelProcessingException($"Malformed delimited value: \"{cellText}\": Expected {expectedFieldsCount} fields, retrieved {fieldsCount}.");
            }

            for (var i = 0; i < fieldsCount; i++)
            {
                structured[i] = CommonRoutines.Normalize(structured[i]);
            }

            return structured;
        }

    }
}
