namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common
{
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System.Runtime.CompilerServices;

    public abstract class ExcelCellProcessor<T> : IExcelCellProcessor
        where T : class, new()
    {
        public const string AnyValueMarker = "*";
        public const string StructureDelimiter = "|";

        public PreProcessedExcelCell Cell { get; protected set; }

        public T? Result { get; private set; }

        public string? CellText => Cell?.TextValue;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool HasSpecificValue(string value)
        {
            return
                    !(string.IsNullOrWhiteSpace(value)
                    || CommonRoutines.AreSimilar(value, AnyValueMarker));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsDelimitedStructure(string cellText)
        {
            return cellText.Contains(StructureDelimiter);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string[] ExtractDelimitedValuesFromCell(string cellText, int expectedFieldsCount)
        {
            var structured = cellText.Split(StructureDelimiter);
            var fieldsCount = structured.Length;

            if (fieldsCount != expectedFieldsCount)
            {
                throw new ExcelCellProcessingException($"Malformed delimited value. Expected {expectedFieldsCount} fields, retrieved {fieldsCount}.", Cell);
            }

            for (var i = 0; i < fieldsCount; i++)
            {
                structured[i] = CommonRoutines.Normalize(structured[i]);
            }

            return structured;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ThrowCellProcessingException(string message)
        {
            throw new ExcelCellProcessingException(message, Cell);
        }

        protected abstract T Extract();

        public void Process(PreProcessedExcelCell cell)
        {
            Cell = cell;

            if (cell != null)
            {
                Result = Extract();
            }
            else
            {
                Result = null;
            }
        }
    }
}
