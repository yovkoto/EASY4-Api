namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.WorkSheetExtractors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.Domain.Classes.Definitions;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses.Availability;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using Light.Easy.Fibre.Domain.Enumerations;
    using System.Runtime.CompilerServices;

    public class UIFieldControlRulesExtractor : RowExtractorBase<UIFieldControlRule>
    {
        private const int DaysRestrictionCellIndex = RowTitleCellIndex + 1;
        private const int FieldConnectionCellIndex = DaysRestrictionCellIndex + 1;

        public UIFieldControlRulesExtractor(PreProcessedExcelSheet workSheet)
            : base(workSheet) { }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private int ParseDays(string text)
        {
            if (!int.TryParse(text, out var result))
            {
                throw new ExcelProcessingException($"Could not parse \"{text}\", expected an integer.");
            }

            if (result < 0)
            {
                throw new ExcelProcessingException($"Invalid value for number of days: {result}, number must be positive.");
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private UIFieldVisibilityTypes ParseVisibilityText(string visibilityText)
        {

            if (!UIFieldsVisibilityTexts.VisibilityTexts.ContainsKey(visibilityText))
            {
                throw new ExcelProcessingException($"Could not convert \"{visibilityText}\" to a field visibility type.");
            }

            return UIFieldsVisibilityTexts.VisibilityTexts[visibilityText];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private DaysRestriction ParseRuleDefinition(string cellText, out UIFieldVisibilityTypes visibility)
        {
            DaysRestriction result = null;

            const string unit = "workdays"; //Forward compatibility: Replace with an enum once e.g. calendar days, hours, etc. are needed.
            const int expectedRuleFieldsCount = 4;

            const int visibilityFieldIndex = 0;
            const int unitFieldIndex = visibilityFieldIndex + 1;
            const int minimumFieldIndex = unitFieldIndex + 1;
            const int maximumFieldIndex = minimumFieldIndex + 1;

            if (!base.HasSpecificValue(cellText))
            {
                throw new ExcelProcessingException($"A rule definition must at least contain a visibility value.");
            }

            var isStructured = base.IsDelimitedStructure(cellText);

            if (isStructured)
            {
                var structured = base.ExtractDelimitedValuesFromCell(cellText, expectedRuleFieldsCount);

                var visibilityText = structured[visibilityFieldIndex];
                visibility = ParseVisibilityText(visibilityText);

                if (structured.Length == expectedRuleFieldsCount)
                {
                    var unitText = structured[unitFieldIndex];

                    if (!CommonRoutines.AreSimilar(unitText, unit))
                    {
                        throw new ExcelProcessingException($"Unit \"{unitText}\" not supported, expected \"{unit}\"");
                    }

                    var minimumRestrictionText = structured[minimumFieldIndex];
                    var min = ParseDays(minimumRestrictionText);

                    var maximumRestrictionText = structured[maximumFieldIndex];
                    int? max = null;

                    if (base.HasSpecificValue(maximumRestrictionText))
                    {
                        max = ParseDays(maximumRestrictionText);

                        if (max <= min)
                        {
                            throw new ExcelProcessingException($"Maximum number of days must be greater than the minimum, got {min} and {max} instead.");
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
                visibility = ParseVisibilityText(cellText);
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private FieldConnection ParseFieldConnections(string cellText)
        {
            FieldConnection result = null;

            if (!string.IsNullOrWhiteSpace(cellText))
            {
                var fieldName = CommonRoutines.GetFirstSimilar(cellText, UIFields.SerializedFieldNames);

                if (string.IsNullOrWhiteSpace(fieldName))
                {
                    throw new ExcelProcessingException($"Could not identify a field matching \"{cellText}\"");
                }

                result = new FieldConnection() { Field = fieldName };
            }

            return result;
        }

        protected override UIFieldControlRule Extract(PreProcessedExcelRow row)
        {
            var daysRestrictionCellText = row.Cells[DaysRestrictionCellIndex].TextValue;
            var daysRestriction = ParseRuleDefinition(daysRestrictionCellText, out var visibility);

            var result = new UIFieldControlRule()
            {
                DaysRestriction = daysRestriction,
                VisibilityType = visibility
            };

            if (row.LastCellIndex == FieldConnectionCellIndex)
            {
                var fieldConnectionCellText = row.Cells[FieldConnectionCellIndex].TextValue;

                //TODO: Days restriction de-duplication.
                var fieldConnection = ParseFieldConnections(fieldConnectionCellText);

                if (fieldConnection != null)
                {
                    fieldConnection.DaysRestriction = daysRestriction;
                }

                result.FieldConnection = fieldConnection;
            }

            return result;
        }

        public UIFieldControlRules ExtractUIFieldControlRules()
        {
            var result = new UIFieldControlRules();

            var extracted = base.ExtractFromWorksheet();

            result.RowTitlesToRules = extracted.ToDictionary(item => item.RowInfo.Title, item => item);

            return result;
        }
    }
}
