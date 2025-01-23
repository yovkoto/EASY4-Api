namespace Light.Easy.Fibre.Domain.Classes.Exceptions
{
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System;
    using System.Text;

    /// <summary>
    /// Excel validation errors should be immediately visible to facilitate
    /// faster updates of faulty tables rather than looking through logs.
    /// </summary>
    public class ExcelProcessingExceptionBase : Exception
    {
        private ExcelProcessingExceptionBase() { }

        private static string RenderExceptionMessage(
                                                        string? specificMessage,
                                                        PreProcessedExcelSheet? workSheet,
                                                        PreProcessedExcelRow? row,
                                                        PreProcessedExcelCell? cell)
        {
            var locationInformation = new List<string>();

            StringBuilder sb = new StringBuilder();

            if (workSheet != null)
            {
                locationInformation.Add($"WorkSheet \"{workSheet.Name}\"");
            }

            if (row != null)
            {
                locationInformation.Add($"Row {row.RowNumber}");
            }

            if (cell != null)
            {
                locationInformation.Add($"Value \"{cell.TextValue}\"");
            }

            if (locationInformation.Any())
            {
                sb.Append(string.Join(',', locationInformation));

                sb.Append(": ");
            }

            sb.Append(specificMessage);

            return sb.ToString();
        }

        protected ExcelProcessingExceptionBase(
                                            string? message,
                                            PreProcessedExcelSheet? workSheet,
                                            PreProcessedExcelRow? row,
                                            PreProcessedExcelCell? cell
                                         )
            : base(RenderExceptionMessage(message, workSheet, row, cell))
        { }
    }
}
