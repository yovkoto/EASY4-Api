namespace Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition
{
    using Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition.Classes;
    using Light.Easy.Fibre.Domain.Classes;
    using Light.Easy.Fibre.Domain.DTO.Responses.Availability;
    using System.Runtime.CompilerServices;

    public class ParsingDefinitionProcessor
    {
        private const string RowsWorksheetName = "Rows";
        private const string UIFieldsMapWorksheetName = "UI Fields Map";
        private const string ValueAliasesWorksheetName = "Value Aliases";
        private const string UIFieldControlRulesWorksheetName = "UI Field Control Rules";

        private const int RowTitleCellIndex = 0;
        private const string AnyValueMarker = "*";
        private const string MultipleValuesMarker = "/";

        private ParsingDefinition parsingDefinition;

        #region Validation routines

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ValidateDuplicateSheet(object property, string properWorksheetName, PreProcessedExcelSheet workSheet)
        {
            if (property != null)
            {
                throw new Exception($"Duplicate worksheet for: \"{properWorksheetName}\" (duplicate name: \"{workSheet.Name}\")");
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ValidateMissingSheet(object property, string properWorksheetName)
        {
            if (property == null)
            {
                throw new Exception($"Missing worksheet \"{properWorksheetName}\"");
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ValidateStructure(PreProcessedExcelSheet sourceWorkSheet, int maxMandatoryCellIndex, out List<string> rowTitles)
        {
            rowTitles = new List<string>();

            for (var i = 0; i < sourceWorkSheet.Rows.Count; i++)
            {
                var row = sourceWorkSheet.Rows[i];

                var titleCell = row.Cells[RowTitleCellIndex];

                var title = titleCell.TextValue;

                if (rowTitles.Any(x => string.Equals(title, x, StringComparison.InvariantCultureIgnoreCase)))
                {
                    throw new Exception($"Worksheet \"{sourceWorkSheet.Name}\": Duplicate row definition for \"{title}\"");
                }

                var lastCellIndex = row.LastCellIndex;

                if (lastCellIndex < maxMandatoryCellIndex)
                {
                    throw new Exception($"Worksheet \"{sourceWorkSheet.Name}\": Not enough cells in row: \"{title}\", identified: {lastCellIndex + 1}, needed: {maxMandatoryCellIndex + 1} ");
                }

                rowTitles.Add(title);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ValidateCompleteness()
        {
            ValidateMissingSheet(parsingDefinition.RowsDefinition, RowsWorksheetName);
            ValidateMissingSheet(parsingDefinition.UIFieldsMap, UIFieldsMapWorksheetName);
            ValidateMissingSheet(parsingDefinition.ValueAliasesMap, ValueAliasesWorksheetName);
            ValidateMissingSheet(parsingDefinition.UIFieldControlRules, UIFieldControlRulesWorksheetName);
        }

        #endregion Validation routines

        private void ParseRowsDefinition(PreProcessedExcelSheet sourceWorkSheet)
        {
            const int restrictToValuesCellIndex = RowTitleCellIndex + 1;

            ValidateDuplicateSheet(parsingDefinition.RowsDefinition, RowsWorksheetName, sourceWorkSheet);

            ValidateStructure(sourceWorkSheet, RowTitleCellIndex, out var rowTitles);

            var result = new RowsDefinition();

            for (var i = 0; i < sourceWorkSheet.Rows.Count; i++)
            {
                var row = sourceWorkSheet.Rows[i];

                var title = rowTitles[i];

                var rowDefinition = new RowDefinition()
                {
                    DefinitionIndex = i,
                    Title = title
                };

                if (row.LastCellIndex > RowTitleCellIndex)
                {
                    var restrictionCell = row.Cells[restrictToValuesCellIndex];
                    var restrictionCellText = restrictionCell.TextValue;

                    if (!(string.IsNullOrWhiteSpace(restrictionCellText) || restrictionCellText == AnyValueMarker))
                    {
                        var restrictToValues = restrictionCellText.Split(MultipleValuesMarker, StringSplitOptions.RemoveEmptyEntries);

                        rowDefinition.RestrictToValues = restrictToValues;
                    }
                }

                result.RowDefinitions.Add(rowDefinition);
            }

            parsingDefinition.RowsDefinition = result;
        }

        private void ParseUIFieldsMap(PreProcessedExcelSheet sourceWorkSheet)
        {
            const int uiFieldsCellIndex = RowTitleCellIndex + 1;

            ValidateDuplicateSheet(parsingDefinition.UIFieldsMap, UIFieldsMapWorksheetName, sourceWorkSheet);

            ValidateStructure(sourceWorkSheet, uiFieldsCellIndex, out var rowTitles);

            var result = new UIFieldsMap();

            for (var i = 0; i < sourceWorkSheet.Rows.Count; i++)
            {
                var row = sourceWorkSheet.Rows[i];

                var title = rowTitles[i];

                var uiFieldsCellText = row.Cells[uiFieldsCellIndex].TextValue;
                var fields = uiFieldsCellText.Split(MultipleValuesMarker, StringSplitOptions.RemoveEmptyEntries);

                result.RowTitlesToUIFields.Add(title, fields);
            }

            parsingDefinition.UIFieldsMap = result;
        }

        private void ParseValueAliasesMap(PreProcessedExcelSheet sourceWorkSheet)
        {
            const int masterValueCellIndex = RowTitleCellIndex + 1;

            ValidateDuplicateSheet(parsingDefinition.ValueAliasesMap, ValueAliasesWorksheetName, sourceWorkSheet);

            ValidateStructure(sourceWorkSheet, masterValueCellIndex, out var rowTitles);

            var result = new ValueAliasesMap();
            var rowsCount = sourceWorkSheet.Rows.Count;

            for (var i = 0; i < rowsCount; i++)
            {
                var row = sourceWorkSheet.Rows[i];

                var value = rowTitles[i];
                var masterValue = row.Cells[masterValueCellIndex].TextValue;

                result.AliasValuesToMasterValues.Add(value, masterValue);
            }

            parsingDefinition.ValueAliasesMap = result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private DaysRestriction DaysRestriction(string rawText)
        {
            DaysRestriction result = null;

            const string delimiter = "|";
            const string unit = "workdays"; //Forward compatibility: Replace with an enum once e.g. calendar days, hours, etc. are needed.

            if (rawText != AnyValueMarker)
            {
                var structured = rawText.Split(delimiter, StringSplitOptions.RemoveEmptyEntries);

                for (var i = 0; i < structured.Length; i++)
                {
                    structured[i] = CommonRoutines.Normalize(structured[i]);
                }
            }

            return result;
        }

        private void ParseUIFieldControlRules(PreProcessedExcelSheet sourceWorkSheet)
        {
            const int daysRestrictionCellIndex = RowTitleCellIndex + 1;
            const int fieldConnectionCellIndex = daysRestrictionCellIndex + 1;

            ValidateDuplicateSheet(parsingDefinition.UIFieldControlRules, UIFieldControlRulesWorksheetName, sourceWorkSheet);

            ValidateStructure(sourceWorkSheet, daysRestrictionCellIndex, out var rowTitles);

            var result = new UIFieldControlRules();

            for (var i = 0; i < sourceWorkSheet.Rows.Count; i++)
            {
                var row = sourceWorkSheet.Rows[i];

                var value = rowTitles[i];
                var daysRestrictionCellText = row.Cells[daysRestrictionCellIndex].TextValue;

                //result.AliasValuesToMasterValues.Add(value, masterValue);
            }

            parsingDefinition.UIFieldControlRules = result;
        }

        public ParsingDefinition Process(PreProcessedExcelFile source)
        {
            parsingDefinition = new ParsingDefinition();

            foreach (var workSheet in source.PreProcessedSheets)
            {
                var workSheetName = workSheet.Name;

                if (CommonRoutines.AreSimilar(workSheetName, RowsWorksheetName))
                {
                    ParseRowsDefinition(workSheet);
                }
                else if (CommonRoutines.AreSimilar(workSheetName, UIFieldsMapWorksheetName))
                {
                    ParseUIFieldsMap(workSheet);
                }
                else if (CommonRoutines.AreSimilar(workSheetName, ValueAliasesWorksheetName))
                {
                    ParseValueAliasesMap(workSheet);
                }
                else if (CommonRoutines.AreSimilar(workSheetName, UIFieldControlRulesWorksheetName))
                {
                    ParseUIFieldControlRules(workSheet);
                }
            }

            ValidateCompleteness();

            return parsingDefinition;
        }
    }
}
