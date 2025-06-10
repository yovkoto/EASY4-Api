namespace Light.Easy.Scim.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.CellProcessors
{
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Scim.Domain.Classes.Definitions;
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics.AvailabilityCombinations;
    using Light.Easy.Scim.Domain.Enumerations;

    public class VisibilityModifiersProcessor : ExcelCellProcessor<VisibilityModifiers>
    {
        private const char KeyValueSeparator = ':';
        private const int FieldNameIndex = 0;
        private const int VisibilityValueIndex = FieldNameIndex + 1;

        private const int ExpectedValuesCount = VisibilityValueIndex + 1;

        protected override VisibilityModifiers Extract()
        {
            VisibilityModifiers result = null;

            if (!string.IsNullOrWhiteSpace(CellText))
            {
                var deMultiplexed = CommonRoutines.DeMultiplex(CellText);

                result = new VisibilityModifiers();

                foreach (var deMux in deMultiplexed)
                {
                    var parts = deMux.Split(KeyValueSeparator);

                    if (parts.Length != ExpectedValuesCount)
                    {
                        ThrowCellProcessingException($"Incorrect visibility modifying field(s) specification.");
                    }

                    var rawFieldName = parts[FieldNameIndex];

                    if (string.IsNullOrWhiteSpace(rawFieldName))
                    {
                        ThrowCellProcessingException($"Empty UI field specified in visibility modifying field.");
                    }

                    var fieldName = CommonRoutines.GetFirstSimilar(rawFieldName, UIFields.SerializedFieldNames);

                    if (string.IsNullOrWhiteSpace(fieldName))
                    {
                        ThrowCellProcessingException($"Could not identify a matching UI field for \"{fieldName}\"");
                    }

                    var rawVisibilityValue = parts[VisibilityValueIndex];

                    if (!Enum.TryParse<UIFieldVisibilityTypes>(rawVisibilityValue, ignoreCase: true, out var visibilityType))
                    {
                        ThrowCellProcessingException($"Could not convert \"{rawVisibilityValue}\" to a visibility value.");
                    }

                    result.Add(fieldName, (int)visibilityType);
                }
            }

            return result;
        }
    }
}
