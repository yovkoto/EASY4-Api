namespace Light.Easy.Fibre.Domain.Classes.Exceptions
{
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Marker exception class; Excel validation errors should be immediately visible to facilitate
    /// a faster updates of faulty tables rather than looking through logs.
    /// </summary>
    public class ExcelProcessingException : Exception
    {
        public ExcelProcessingException() { }

        public ExcelProcessingException(string? message) : base(message) { }

        public ExcelProcessingException(string? message, Exception? innerException) : base(message, innerException) { }

        protected ExcelProcessingException(SerializationInfo info, StreamingContext context) : base(info, context) { }
    }
}
