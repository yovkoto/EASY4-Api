namespace Light.Easy.Scim.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.CellProcessors
{
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Scim.Domain.Classes.Definitions;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics.AvailabilityCombinations;

    public class FieldConnectionProcessor : ExcelCellProcessor<FieldConnection>
    {
        protected override FieldConnection Extract()
        {
            FieldConnection result = null;

            if (!string.IsNullOrWhiteSpace(CellText))
            {
                var fieldName = CommonRoutines.GetFirstSimilar(CellText, UIFields.SerializedFieldNames);

                if (!string.IsNullOrWhiteSpace(fieldName))
                {
                    result = new FieldConnection() { Field = fieldName };
                }
            }

            return result;
        }
    }
}
