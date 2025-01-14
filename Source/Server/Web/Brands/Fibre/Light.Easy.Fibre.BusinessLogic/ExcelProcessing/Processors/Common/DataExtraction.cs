namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common
{
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System.Runtime.CompilerServices;

    public static class DataExtraction
    {
        private const string AnyValueMarker = "*";

        public const string MultipleValuesMarker = "/";
        public const int RowTitleCellIndex = 0;

        private static void ValidateStructure(PreProcessedExcelSheet sourceWorkSheet, int maxMandatoryCellIndex, out List<string> rowTitles)
        {
            rowTitles = new List<string>();

            for (var i = 0; i < sourceWorkSheet.Rows.Count; i++)
            {
                var row = sourceWorkSheet.Rows[i];

                var titleCell = row.Cells[RowTitleCellIndex];

                var title = titleCell.TextValue;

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
                        for (var j = 0; j < existingCellCount; j++)
                        {
                            var currentCellText = row.Cells[j].TextValue;
                            var existingCellText = existingRow.Cells[j].TextValue;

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
                        throw new Exception($"Worksheet \"{sourceWorkSheet.Name}\", row {i + 1}: Duplicate row title \"{title}\": {errorText}");
                    }
                }

                var lastCellIndex = row.LastCellIndex;

                if (lastCellIndex < maxMandatoryCellIndex)
                {
                    throw new Exception($"Worksheet \"{sourceWorkSheet.Name}\": Not enough cells in row: \"{title}\", identified: {lastCellIndex + 1}, needed: {maxMandatoryCellIndex + 1} ");
                }

                rowTitles.Add(title);
            }
        }

        public static List<T> ExtractFromWorksheet<T>(
                                                        PreProcessedExcelSheet sourceWorkSheet,
                                                        Func<PreProcessedExcelRow, T> extractionFunc,
                                                        Action<T, string>? titleAction = null
                                                      )
            where T : IExcelRowItem
        {
            ValidateStructure(sourceWorkSheet, RowTitleCellIndex, out var rowTitles);

            var result = new List<T>();

            var rowCount = sourceWorkSheet.Rows.Count;

            for (var i = 0; i < rowCount; i++)
            {
                var row = sourceWorkSheet.Rows[i];

                var title = rowTitles[i];

                var item = extractionFunc(row);

                if (item != null)
                {
                    var rowInfo = new ExcelRowInfo()
                    {
                        Index = i,
                        Title = title
                    };

                    item.RowInfo = rowInfo;

                    titleAction?.Invoke(item, title);

                    result.Add(item);
                }
            }
            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasSpecificValue(string value)
        {
            return
                    !(string.IsNullOrWhiteSpace(value)
                    || CommonRoutines.AreSimilar(value, AnyValueMarker));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string[] ExtractDelimitedValuesFromCell(string cellText, int expectedFieldsCount)
        {
            const string delimiter = "|";

            var structured = cellText.Split(delimiter);
            var fieldsCount = structured.Length;

            if (fieldsCount != expectedFieldsCount)
            {
                throw new Exception($"Malformed delimited value: \"{cellText}\": Expected {expectedFieldsCount} fields, retrieved {fieldsCount}.");
            }

            for (var i = 0; i < fieldsCount; i++)
            {
                structured[i] = CommonRoutines.Normalize(structured[i]);
            }

            return structured;
        }

    }
}
