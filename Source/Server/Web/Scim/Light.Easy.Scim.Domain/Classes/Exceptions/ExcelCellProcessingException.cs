namespace Light.Easy.Scim.Domain.Classes.Exceptions
{
    using Light.Easy.Scim.Domain.Classes.Processing;

    public class ExcelCellProcessingException : ExcelProcessingExceptionBase
    {
        public ExcelCellProcessingException(string? message, PreProcessedExcelCell cell)
            : base(message, cell?.Row?.WorkSheet, cell?.Row, cell) { }
    }
}
