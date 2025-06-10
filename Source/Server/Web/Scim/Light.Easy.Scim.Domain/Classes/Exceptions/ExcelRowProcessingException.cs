namespace Light.Easy.Scim.Domain.Classes.Exceptions
{
    using Light.Easy.Scim.Domain.Classes.Processing;

    public class ExcelRowProcessingException : ExcelProcessingExceptionBase
    {
        public ExcelRowProcessingException(string? message, PreProcessedExcelRow row)
            : base(message, row?.WorkSheet, row, cell: null) { }
    }
}
