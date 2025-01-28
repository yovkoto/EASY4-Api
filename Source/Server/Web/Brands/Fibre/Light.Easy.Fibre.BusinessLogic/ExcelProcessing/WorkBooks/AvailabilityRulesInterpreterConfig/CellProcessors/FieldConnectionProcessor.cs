namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.CellProcessors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.Domain.Classes.Definitions;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses.Availability;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;

    public class FieldConnectionProcessor : ExcelCellProcessor<FieldConnection>
    {
        protected override FieldConnection Extract()
        {
            FieldConnection result = null;

            if (!string.IsNullOrWhiteSpace(CellText))
            {
                var fieldName = CommonRoutines.GetFirstSimilar(CellText, UIFields.SerializedFieldNames);

                if (string.IsNullOrWhiteSpace(fieldName))
                {
                    throw new ExcelCellProcessingException($"Could not identify a matching UI field", Cell);
                }

                result = new FieldConnection() { Field = fieldName };
            }

            return result;
        }
    }
}
