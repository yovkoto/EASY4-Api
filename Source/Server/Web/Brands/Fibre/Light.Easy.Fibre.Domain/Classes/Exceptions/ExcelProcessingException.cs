namespace Light.Easy.Fibre.Domain.Classes.Exceptions
{
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Excel validation errors should be immediately visible to facilitate
    /// faster updates of faulty tables rather than looking through logs.
    /// </summary>
    public class ExcelProcessingException : Exception
    {
        public ExcelProcessingException() { }
                
        public ExcelProcessingException(string? message, PreProcessedExcelSheet? workSheet)
            : base($"{workSheet?.Name ?? "Unknown"} worksheet: {message}") { }
        
        public ExcelProcessingException(string? message)
            : this(message, null) { }
    }
}
