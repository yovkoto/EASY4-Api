namespace Light.Easy.Fibre.Domain.Classes.Exceptions
{
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class ExcelWorkSheetProcessingException : ExcelProcessingExceptionBase
    {
        public ExcelWorkSheetProcessingException(string? message, PreProcessedExcelSheet? workSheet)
            : base(message, workSheet, row: null, cell: null) { }
    }
}
