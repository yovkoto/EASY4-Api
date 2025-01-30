namespace Light.Easy.Fibre.Domain.Classes.Exceptions
{
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class ExcelCellProcessingException : ExcelProcessingExceptionBase
    {
        public ExcelCellProcessingException(string? message, PreProcessedExcelCell cell)
            : base(message, cell?.Row?.WorkSheet, cell?.Row, cell) { }
    }
}
