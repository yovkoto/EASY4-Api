namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using NPOI.XSSF.UserModel;

    public class AvailabilityRules : ProcessedWorkbookBase
    {
        public List<AvailabilityRulesRow> Rows { get; set; }

        public int ColumnCount { get; set; }

        public byte[] AsXLSXBytes()
        {
            var workBook = new XSSFWorkbook();
            var workSheet = workBook.CreateSheet("Interpreted Rules");

            var rowCount = Rows.Count;

            var charCounts = new int[ColumnCount];

            //2025 03 31 MS - NPOI's AutoSizeColumn() method currently is not a viable option.
            //It internally uses System.Drawing, which leads to a PlatformNotSupportedException.

            //The method itself doesn't work correctly in general, as it miscalculates the width of the columns
            //and hides a few of the right-most characters.

            const int widthPerCharacter = 270;

            for (var rowIndex = 0; rowIndex < rowCount; rowIndex++)
            {
                var row = Rows[rowIndex];
                var excelRow = workSheet.CreateRow(rowIndex);

                for (var columnIndex = 0; columnIndex < ColumnCount; columnIndex++)
                {
                    var cell = excelRow.CreateCell(columnIndex);
                    var value = row.Values[columnIndex];

                    cell.SetCellValue(value);

                    var charCount = value.Length;

                    charCounts[columnIndex] = Math.Max(charCount, charCounts[columnIndex]);
                }
            }

            for (var i = 0; i < ColumnCount; i++)
            {
                //workSheet.AutoSizeColumn(i); --> PlatformNotSupported exception & doesn't work in general.

                var charCount = charCounts[i];
                var size = charCount * widthPerCharacter;
                workSheet.SetColumnWidth(i, size);
            }

            using (var ms = new MemoryStream())
            {
                workBook.Write(ms);

                return ms.ToArray();
            }
        }
    }
}
