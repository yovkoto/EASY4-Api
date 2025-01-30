namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.CellProcessors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.Domain.Classes.Definitions;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses.Availability;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using Light.Easy.Fibre.Domain.Enumerations;
    using System.Runtime.CompilerServices;

    public class DaysRestrictionProcessor : ExcelCellProcessor<DaysRestriction>
    {
        private const string SupportedTimeUnit = "workdays"; //Forward compatibility: Replace with an enum once e.g. calendar days, hours, etc. are needed.
        private const int ExpectedRuleFieldsCount = 4;

        private const int VisibilityFieldIndex = 0;
        private const int UnitFieldIndex = VisibilityFieldIndex + 1;
        private const int MinimumFieldIndex = UnitFieldIndex + 1;
        private const int MaximumFieldIndex = MinimumFieldIndex + 1;

        public UIFieldVisibilityTypes VisibilityType { get; private set; }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private int ParseDays(string text)
        {
            if (!int.TryParse(text, out var result))
            {
                throw new ExcelCellProcessingException($"Could not parse value, expected an integer.", Cell);
            }

            if (result < 0)
            {
                throw new ExcelCellProcessingException($"Invalid value for number of days: {result}, number must be positive.", Cell);
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private UIFieldVisibilityTypes ParseVisibilityText(string visibilityText)
        {

            if (!UIFieldsVisibilityTexts.VisibilityTexts.ContainsKey(visibilityText))
            {
                throw new ExcelCellProcessingException($"Could not parse value to a field visibility type.", Cell);
            }

            return UIFieldsVisibilityTexts.VisibilityTexts[visibilityText];
        }

        protected override DaysRestriction Extract()
        {
            DaysRestriction result = null;

            if (!HasSpecificValue(CellText))
            {
                throw new ExcelRowProcessingException($"A rule definition must at least contain a visibility value.", Cell.Row);
            }

            var isStructured = IsDelimitedStructure(CellText);

            if (isStructured)
            {
                var structured = ExtractDelimitedValuesFromCell(CellText, ExpectedRuleFieldsCount);

                var visibilityText = structured[VisibilityFieldIndex];
                VisibilityType = ParseVisibilityText(visibilityText);

                if (structured.Length == ExpectedRuleFieldsCount)
                {
                    var unitText = structured[UnitFieldIndex];

                    if (!CommonRoutines.AreSimilar(unitText, SupportedTimeUnit))
                    {
                        throw new ExcelCellProcessingException($"Time unit not supported, expected \"{SupportedTimeUnit}\"", Cell);
                    }

                    var minimumRestrictionText = structured[MinimumFieldIndex];
                    var min = ParseDays(minimumRestrictionText);

                    var maximumRestrictionText = structured[MaximumFieldIndex];
                    int? max = null;

                    if (HasSpecificValue(maximumRestrictionText))
                    {
                        max = ParseDays(maximumRestrictionText);

                        if (max <= min)
                        {
                            throw new ExcelCellProcessingException($"Maximum number of days must be greater than the minimum.", Cell);
                        }
                    }

                    result = new DaysRestriction()
                    {
                        Min = min,
                        Max = max
                    };
                }
            }
            else
            {
                VisibilityType = ParseVisibilityText(CellText);
            }

            return result;
        }
    }
}
