namespace Light.Easy.Scim.Domain.Classes.Exceptions
{
    public class GeneralExcelProcessingException : ExcelProcessingExceptionBase
    {
        public GeneralExcelProcessingException(string? message)
            : base(message, workSheet: null, row: null, cell: null)
        { }
    }
}
