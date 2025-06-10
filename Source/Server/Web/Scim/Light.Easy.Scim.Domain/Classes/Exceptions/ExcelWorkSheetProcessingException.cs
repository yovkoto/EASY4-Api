namespace Light.Easy.Scim.Domain.Classes.Exceptions
{
    using Light.Easy.Scim.Domain.Classes.Processing;

    public class ExcelWorkSheetProcessingException : ExcelProcessingExceptionBase
    {
        public ExcelWorkSheetProcessingException(string? message, PreProcessedExcelSheet? workSheet)
            : base(message, workSheet, row: null, cell: null) { }
    }
}
