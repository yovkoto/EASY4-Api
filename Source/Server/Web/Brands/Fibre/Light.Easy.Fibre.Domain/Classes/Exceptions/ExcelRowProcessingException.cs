namespace Light.Easy.Fibre.Domain.Classes.Exceptions
{
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class ExcelRowProcessingException : ExcelProcessingExceptionBase
    {
        public ExcelRowProcessingException(string? message, PreProcessedExcelRow row)
            : base(message, row?.WorkSheet, row, cell: null) { }
    }
}
