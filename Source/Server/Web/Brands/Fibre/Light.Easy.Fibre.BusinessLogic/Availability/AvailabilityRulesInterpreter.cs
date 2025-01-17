namespace Light.Easy.Fibre.BusinessLogic.Availability
{
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Fibre.Domain.Classes.Definitions;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses.Availability;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Enumerations;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Linq;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common.Enumerations;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes;

    public class AvailabilityRulesInterpreter
    {
        private const string DefaultCombinationDescriptorsValue = "OTHER";
        private const UIFieldVisibilityTypes DefaultFieldVisibility = UIFieldVisibilityTypes.Optional;
        private const UIFieldVisibilityTypes DefaultUnspecifiedFieldVisibility = UIFieldVisibilityTypes.Disabled;

        private static readonly Combination DefaultCombination = new Combination()
        {
            AccessSupplier = DefaultCombinationDescriptorsValue,
            AvailabilityIndicator = DefaultCombinationDescriptorsValue,
            SalesPhase = DefaultCombinationDescriptorsValue,

            Fields = GetDefaultCombinationFields()
        };

        private static readonly AvailabilityRulesRowTypes[] combinationPropertiesRowTypes =
        {
            AvailabilityRulesRowTypes.AccessSupplier,
            AvailabilityRulesRowTypes.AvailabilityIndicator,
            AvailabilityRulesRowTypes.SalesPhase
        };

        private readonly AvailabilityRulesInterpreterConfig interpreterConfig;
        private readonly AvailabilityRules rows;

        private AvailabilityRules interpretedRows;
        private Dictionary<AvailabilityRulesRowTypes, AvailabilityRulesRow> combinationPropertiesRows;

        private string[][] combinationColumns;

        private List<Combination> combinations;

        public AvailabilityRulesInterpreter(
                                                AvailabilityRulesInterpreterConfig rulesInterpreterConfig,
                                                AvailabilityRules rulesRows
                                            )
        {
            interpreterConfig = rulesInterpreterConfig;
            rows = rulesRows;
        }

        private static Dictionary<string, CombinationField> GetDefaultCombinationFields()
        {
            var result = new Dictionary<string, CombinationField>();

            foreach (var fieldName in UIFields.SerializedFieldNames)
            {
                var combinationField = new CombinationField()
                {
                    Visibility = (int)DefaultFieldVisibility
                };

                result.Add(fieldName, combinationField);
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void SetRowType(AvailabilityRulesRow row)
        {
            var title = row.RowInfo.Title;

            foreach (var pair in interpreterConfig.RowsDefinition.CellTitlesToRowTypes)
            {
                if (CommonRoutines.AreSimilar(title, pair.Key))
                {
                    var rowType = pair.Value;

                    row.RowType = rowType;

                    if (combinationPropertiesRowTypes.Any(x => x == rowType))
                    {
                        combinationPropertiesRows.Add(rowType, row);
                    }
                }
            }

            //Is it a UI field row?
            if (row.RowType == AvailabilityRulesRowTypes.Unknown)
            {
                foreach (var pair in interpreterConfig.UIFieldsMap.RowTitlesToUIFields)
                {
                    if (CommonRoutines.AreSimilar(title, pair.Key))
                    {
                        row.RowType = AvailabilityRulesRowTypes.UIField;
                    }
                }
            }

            if (row.RowType == AvailabilityRulesRowTypes.Unknown)
            { //TODO: This must be a validation warning, not an error.
              //  throw new ExcelRowProcessingException($"Can not determine the type of row, title cell: \"{title}\" not part of interpreter config.", row.RowInfo.Row);
            }
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PurgeCharacters(AvailabilityRulesRow row)
        {
            var title = row.RowInfo.Title;
            var rowDefinition = interpreterConfig.RowsDefinition.RowDefinitions.SingleOrDefault(x => x.RowInfo.Title == title);

            if (rowDefinition != null)
            {
                var discardedCharacters = rowDefinition.DiscardedCharacters;
                if (discardedCharacters != null)
                {
                    var values = row.Values;
                    var valuesCount = values.Length;

                    for (var i = 0; i < valuesCount; i++)
                    {
                        var rawValue = values[i];

                        var sb = new StringBuilder();

                        for (var j = 0; j < rawValue.Length; j++)
                        {
                            var character = rawValue[j];

                            if (!discardedCharacters.Contains(character))
                            {
                                sb.Append(character);
                            }
                        }

                        values[i] = sb.ToString();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ApplyAliasMap(AvailabilityRulesRow row)
        {
            var values = row.Values;
            var count = values.Length;

            for (var i = 0; i < count; i++)
            {
                var value = values[i];

                foreach (var pair in interpreterConfig.ValueAliasesMap.AliasValuesToMasterValues)
                {
                    if (CommonRoutines.AreSimilar(value, pair.Key))
                    {
                        values[i] = pair.Value.MasterValue;

                        break;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Validate()
        {
            var missingCombinationProperties = combinationPropertiesRowTypes
                                                    .Where(x => !combinationPropertiesRows.ContainsKey(x))
                                                    .ToArray();

            if (missingCombinationProperties.Any())
            {
                throw new GeneralExcelProcessingException($"No rows identified that correspond to combination property/ies: {string.Join(',', missingCombinationProperties)}");
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ProcessRow(AvailabilityRulesRow row)
        {
            SetRowType(row);

            PurgeCharacters(row);

            ApplyAliasMap(row);
        }

        private void LoadInterpretedColumns()
        {
            var columnCount = interpretedRows.ColumnCount;

            combinationColumns = new string[columnCount][];
            var rowCount = interpretedRows.Rows.Count;

            for (var i = 0; i < columnCount; i++)
            {
                var rowValues = new string[rowCount];

                for (var j = 0; j < rowCount; j++)
                {
                    var row = interpretedRows.Rows[j];

                    rowValues[j] = row.Values[i];
                }

                combinationColumns[i] = rowValues;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private UIFieldControlRule GetRule(string textValue)
        {
            var uiFieldControlRules = interpreterConfig.UIFieldControlRules;
            var result = uiFieldControlRules.RowTitlesToRules[textValue];

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void SetupUIFieldRule(Combination combination, string rowTitleCellValue, string textValue)
        {
            UIFieldVisibilityTypes visibility;
            UIFieldControlRule rule = null;

            var combinationField = new CombinationField();

            if (!UIFieldsVisibilityTexts.VisibilityTexts.ContainsKey(textValue))
            {
                rule = GetRule(textValue);
                visibility = rule.VisibilityType;

                combinationField.Rules = new Rules()
                {
                    DaysRestriction = rule.DaysRestriction,

                    //Note: currently the json defines multiple field connections, however, we only have a single per-field(s) connection
                    //in the Excel.
                    //TODO: Cleanup the json or handle multiple field connections parsing.
                    FieldConnections =
                                        rule.FieldConnection != null
                                        ? [rule.FieldConnection]
                                        : null
                };
            }
            else
            {
                visibility = UIFieldsVisibilityTexts.VisibilityTexts[textValue];
            }

            combinationField.Visibility = (int)visibility;

            var fieldsMap = interpreterConfig.UIFieldsMap;

            var mapItem = fieldsMap.RowTitlesToUIFields[rowTitleCellValue];

            // This will demultiplex the field rules for multiple fields.
            var fields = mapItem.UIFields;

            if (fields != null)
            {
                foreach (var field in fields)
                {
                    combination.Fields.Add(field, combinationField);
                }
            }
        }

        private List<Combination> DeMultiplexCombinations(List<Combination> rawCombinations)
        {
            var result = new List<Combination>();

            foreach (var combination in rawCombinations)
            {
                // Currently, combinations seem to be multiplexed only by the availability indicator in the Excel file.

                var availabilityIndicator = combination.AvailabilityIndicator;

                var deMultiplexedValues = CommonRoutines.DeMultiplex(availabilityIndicator);

                foreach (var deMultiplexedValue in deMultiplexedValues)
                {
                    var deMultiplexedCombination = combination.CloneBinary();
                    deMultiplexedCombination.AvailabilityIndicator = deMultiplexedValue;

                    result.Add(deMultiplexedCombination);
                }
            }

            return result;
        }

        private void PostProcess(List<Combination> rawCombinations)
        {
            foreach (var combination in rawCombinations)
            {
                var uifields = combination.Fields;

                var enrichedUIFields = new Dictionary<string, CombinationField>();

                foreach (var uiFieldName in UIFields.SerializedFieldNames)
                {
                    CombinationField field;

                    if (uifields.ContainsKey(uiFieldName))
                    {
                        field = uifields[uiFieldName];
                    }
                    else
                    {
                        field = new CombinationField() { Visibility = (int)DefaultUnspecifiedFieldVisibility };
                    }

                    enrichedUIFields.Add(uiFieldName, field);
                }

                combination.Fields = enrichedUIFields;
            }
        }

        private void GenerateCombinations()
        {
            var combinationsRaw = new List<Combination>();

            const int titleCellColumnIndex = 0;
            const int firstCombinationColumnIndex = titleCellColumnIndex + 1;
            var combinationColumnsCount = combinationColumns.Length;

            for (var i = firstCombinationColumnIndex; i < combinationColumnsCount; i++)
            {
                var columnValues = combinationColumns[i];
                var rowCount = columnValues.Length;

                var combination = new Combination()
                {
                    Fields = new Dictionary<string, CombinationField>()
                };

                for (var j = 0; j < rowCount; j++)
                {
                    var interpretedRow = interpretedRows.Rows[j];
                    var value = columnValues[j];

                    switch (interpretedRow.RowType)
                    {
                        case AvailabilityRulesRowTypes.AccessSupplier:
                            combination.AccessSupplier = value;
                            break;
                        case AvailabilityRulesRowTypes.AvailabilityIndicator:
                            combination.AvailabilityIndicator = value;
                            break;
                        case AvailabilityRulesRowTypes.SalesPhase:
                            combination.SalesPhase = value;
                            break;
                        case AvailabilityRulesRowTypes.UIField:
                            var fieldTitle = interpretedRow.Values[titleCellColumnIndex];
                            SetupUIFieldRule(combination, fieldTitle, value);
                            break;
                    }
                }

                combinationsRaw.Add(combination);
            }

            PostProcess(combinationsRaw);

            combinations = DeMultiplexCombinations(combinationsRaw);

            if (!combinations.Any(x =>
                                    x.AccessSupplier == DefaultCombination.AccessSupplier
                                    && x.AvailabilityIndicator == DefaultCombination.AvailabilityIndicator
                                    && x.SalesPhase == DefaultCombination.SalesPhase
                                   ))
            {
                combinations.Add(DefaultCombination);
            }
        }

        public AvailabilityRules Interpret()
        {
            combinationPropertiesRows = new Dictionary<AvailabilityRulesRowTypes, AvailabilityRulesRow>();

            foreach (var row in rows.Rows)
            {
                ProcessRow(row);
            }

            Validate();

            interpretedRows = rows;

            LoadInterpretedColumns();

            GenerateCombinations();

            return rows;
        }

        public string[][] GetCombinationColumns() => combinationColumns;

        public AvailabilityResponse GenerateAvailabilityResponse()
        {
            var response = new AvailabilityResponse();

            response.Combinations = combinations;

            return response;
        }

    }
}
