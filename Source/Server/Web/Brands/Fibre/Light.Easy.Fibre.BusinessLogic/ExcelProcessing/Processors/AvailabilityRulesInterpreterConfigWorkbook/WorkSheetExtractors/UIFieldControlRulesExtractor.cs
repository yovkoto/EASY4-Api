namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.WorkSheetExtractors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.Domain.Classes.Definitions;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses.Availability;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System.Runtime.CompilerServices;

    public class UIFieldControlRulesExtractor
    {
        private const int DaysRestrictionCellIndex = DataExtraction.RowTitleCellIndex + 1;
        private const int FieldConnectionCellIndex = DaysRestrictionCellIndex + 1;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private int ParseDays(string text)
        {
            if (!int.TryParse(text, out var result))
            {
                throw new Exception($"Could not parse \"{text}\", expected an integer.");
            }

            if (result < 0)
            {
                throw new Exception($"Invalid value for number of days: {result}, number must be positive.");
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private DaysRestriction ParseDaysRestriction(string cellText)
        {
            DaysRestriction result = null;

            const string unit = "workdays"; //Forward compatibility: Replace with an enum once e.g. calendar days, hours, etc. are needed.
            const int expectedRuleFieldsCount = 3;
            const int unitFieldIndex = 0;
            const int minimumFieldIndex = unitFieldIndex + 1;
            const int maximumFieldIndex = minimumFieldIndex + 1;

            if (DataExtraction.HasSpecificValue(cellText))
            {
                var structured = DataExtraction.ExtractDelimitedValuesFromCell(cellText, expectedRuleFieldsCount);
                var unitText = structured[unitFieldIndex];

                if (!CommonRoutines.AreSimilar(unitText, unit))
                {
                    throw new Exception($"Unit \"{unitText}\" not supported, expected \"{unit}\"");
                }

                var minimumRestrictionText = structured[minimumFieldIndex];
                var min = ParseDays(minimumRestrictionText);

                var maximumRestrictionText = structured[maximumFieldIndex];
                int? max = null;

                if (DataExtraction.HasSpecificValue(maximumRestrictionText))
                {
                    max = ParseDays(maximumRestrictionText);

                    if (max <= min)
                    {
                        throw new Exception($"Maximum number of days must be greater than the minimum, got {min} and {max} instead.");
                    }
                }

                result = new DaysRestriction()
                {
                    Min = min,
                    Max = max
                };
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
                    throw new Exception($"Could not identify a field matching \"{cellText}\"");
                }

                result = new FieldConnection() { Field = fieldName };
            }

            return result;
        }

        private UIFieldControlRule ExtractSingle(PreProcessedExcelRow row)
        {
            var daysRestrictionCellText = row.Cells[DaysRestrictionCellIndex].TextValue;
            var daysRestriction = ParseDaysRestriction(daysRestrictionCellText);

            var result = new UIFieldControlRule()
            {
                DaysRestriction = daysRestriction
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

        public UIFieldControlRules ExtractUIFieldControlRules(PreProcessedExcelSheet sourceWorkSheet)
        {
            var result = new UIFieldControlRules();

            var extracted = DataExtraction.ExtractFromWorksheet(sourceWorkSheet, ExtractSingle);

            result.RowTitlesToRules = extracted.ToDictionary(item => item.RowInfo.Title, item => item);

            return result;
        }
    }
}
