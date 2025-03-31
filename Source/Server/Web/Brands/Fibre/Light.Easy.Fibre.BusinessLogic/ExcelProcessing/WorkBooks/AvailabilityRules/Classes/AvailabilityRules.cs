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

            for (var rowIndex = 0; rowIndex < rowCount; rowIndex++)
            {
                var row = Rows[rowIndex];
                var excelRow = workSheet.CreateRow(rowIndex);

                for (var columnIndex = 0; columnIndex < ColumnCount; columnIndex++)
                {
                    var cell = excelRow.CreateCell(columnIndex);
                    var value = row.Values[columnIndex];

                    cell.SetCellValue(value);
                }
            }

            for (var i = 0; i < ColumnCount; i++)
            {
                workSheet.AutoSizeColumn(i);
            }

            using (var ms = new MemoryStream())
            {
                workBook.Write(ms);

                return ms.ToArray();
            }
        }
    }
}
