namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing
{
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Fibre.Domain.Classes.Definitions;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Enumerations;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Linq;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common.Enumerations;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig;
    using Newtonsoft.Json;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics.AvailabilityCombinations;

    public class AvailabilityRulesInterpreter
    {
        private const int FirstRowDataCellIndex = 1;

        ///This will be set for all fields of the "OTHER" combination
        private const UIFieldVisibilityTypes DefaultFieldVisibilityForDefaultCombination = UIFieldVisibilityTypes.Optional;

        ///This will be set for every field, that is not defined in the Excel.
        private const UIFieldVisibilityTypes DefaultUnspecifiedFieldVisibility = UIFieldVisibilityTypes.Disabled;

        private const OrderKinds DefaultCombinationOrderKind = OrderKinds.Order;

        private const string DefaultCombinationUIHint = null;

        public const string DefaultCombinationDescriptorsValue = "OTHER";

        private static readonly AvailabilityCombination DefaultCombination = new AvailabilityCombination()
        {
            AccessSupplier = DefaultCombinationDescriptorsValue,
            AvailabilityIndicator = DefaultCombinationDescriptorsValue,
            SalesPhase = DefaultCombinationDescriptorsValue,
            OrderKind = DefaultCombinationOrderKind,
            UIHint = DefaultCombinationUIHint,

            Fields = GetDefaultCombinationFields()
        };

        private static readonly AvailabilityRulesRowTypes[] combinationPropertiesRowTypes =
        {
            AvailabilityRulesRowTypes.AccessSupplier,
            AvailabilityRulesRowTypes.AvailabilityIndicator,
            AvailabilityRulesRowTypes.SalesPhase,
            AvailabilityRulesRowTypes.OrderKind
        };

        private readonly AvailabilityRulesInterpreterConfig interpreterConfig;
        private readonly AvailabilityRules rows;

        private AvailabilityRules interpretedRows;
        private Dictionary<AvailabilityRulesRowTypes, AvailabilityRulesRow> combinationPropertiesRows;

        private string[][] combinationColumns;

        public List<AvailabilityCombination> Combinations { get; private set; }

        public AvailabilityRulesInterpreter(
                                                AvailabilityRulesInterpreterConfig rulesInterpreterConfig,
                                                AvailabilityRules rulesRows
                                            )
        {
            interpreterConfig = rulesInterpreterConfig;
            rows = rulesRows;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void AddWarning(string text)
        {
            rows.Warnings.Add(text);
        }

        private static Dictionary<string, CombinationField> GetDefaultCombinationFields()
        {
            var result = new Dictionary<string, CombinationField>();

            foreach (var fieldName in UIFields.SerializedFieldNames)
            {
                var combinationField = new CombinationField()
                {
                    Visibility = (int)DefaultFieldVisibilityForDefaultCombination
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
            {
                AddWarning($"Ignoring row, title cell: \"{title}\" not mentioned in interpreter config XLSX.");
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ForEveryDataCell(AvailabilityRulesRow row, Action<int, string> textValueAction)
        {
            var values = row.Values;
            var valuesCount = values.Length;

            for (var i = FirstRowDataCellIndex; i < valuesCount; i++)
            {
                var rawValue = values[i];

                textValueAction(i, rawValue);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PurgeCharacters(AvailabilityRulesRow row)
        {
            var rowTitle = row.RowInfo.Title;
            var rowDefinition = interpreterConfig.RowsDefinition[rowTitle];
            var discardedCharacters = rowDefinition?.DiscardedCharacters;

            if (discardedCharacters != null && discardedCharacters.Any())
            {
                ForEveryDataCell(row, (cellIndex, rawValue) =>
                {
                    var sb = new StringBuilder();

                    for (var j = 0; j < rawValue.Length; j++)
                    {
                        var character = rawValue[j];

                        if (!discardedCharacters.Contains(character))
                        {
                            sb.Append(character);
                        }
                    }

                    row.Values[cellIndex] = sb.ToString();
                });
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ValidateValuesRestriction(AvailabilityRulesRow row)
        {
            var rowTitle = row.RowInfo.Title;
            var rowDefinition = interpreterConfig.RowsDefinition[rowTitle];
            var allowedValues = rowDefinition?.AllowedValues;

            if (allowedValues != null && allowedValues.Any())
            {
                var notAllowedValues = new List<string>();

                ForEveryDataCell(row, (cellIndex, rawValue) =>
                {
                    if (!allowedValues.Contains(rawValue))
                    {
                        //Is it a multiplexed value?
                        var deMultiplexedValues = CommonRoutines.DeMultiplex(rawValue);

                        foreach (var deMux in deMultiplexedValues)
                        {
                            if (!allowedValues.Any(x => CommonRoutines.AreSimilar(deMux, x, normalizeComparedTo: true)))
                            {
                                notAllowedValues.Add(rawValue);
                                break;
                            }
                        }
                    }
                });

                if (notAllowedValues.Any())
                {
                    throw new ExcelRowProcessingException($"Value (s) {string.Join(',', notAllowedValues)} not in allowed values for row.", row.RowInfo.Row);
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

            ValidateValuesRestriction(row);

            ApplyAliasMap(row);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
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

        private UIFieldControlRule GetRule(string textValue)
        {
            var rowTitlesToRules = interpreterConfig.UIFieldControlRules.RowTitlesToRules;

            if (!rowTitlesToRules.ContainsKey(textValue))
            {
                throw new GeneralExcelProcessingException($"The value \"{textValue}\" is not recognized as a visibility constraint. Check the spelling, and/or \"{AvailabilityRulesInterpreterConfigWorkBookProcessor.UIFieldControlRulesWorksheetName}\" worksheet if the value is intended as a rule definition.");
            }

            var result = rowTitlesToRules[textValue];

            return result;
        }

        private void SetupUIFieldRule(AvailabilityCombination combination, string rowTitleCellValue, string textValue)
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
                    //TODO: Cleanup the json or handle multiple field connections parsing; Refactor
                    //with the VisibilityModifiers in mind (make it part of field connections, etc.)
                    FieldConnections =
                                        rule.FieldConnection != null
                                        ? [rule.FieldConnection]
                                        : null,

                    VisibilityModifiers = rule.VisibilityModifiers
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

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private List<AvailabilityCombination> DeMultiplexCombinations(List<AvailabilityCombination> rawCombinations)
        {
            var result = new List<AvailabilityCombination>();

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

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void FillMissingFields(List<AvailabilityCombination> rawCombinations)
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

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void DeDuplicateCombinations()
        {
            var sieve = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, string>>>>();

            var distinctCombinations = new List<AvailabilityCombination>();

            foreach (var combination in Combinations)
            {
                var supplier = combination.AccessSupplier;
                var availability = combination.AvailabilityIndicator;
                var salesPhase = combination.SalesPhase;

                var isUnique = false;

                if (!sieve.ContainsKey(supplier))
                {
                    sieve.Add(supplier, new Dictionary<string, Dictionary<string, Dictionary<string, string>>>());
                }

                var supplierSieve = sieve[supplier];

                if (!supplierSieve.ContainsKey(availability))
                {
                    supplierSieve.Add(availability, new Dictionary<string, Dictionary<string, string>>());
                }

                var availabilitySieve = supplierSieve[availability];

                if (!availabilitySieve.ContainsKey(salesPhase))
                {
                    availabilitySieve.Add(salesPhase, new Dictionary<string, string>());

                    isUnique = true;
                }

                var salesPhaseSieve = availabilitySieve[salesPhase];

                foreach (var pair in combination.Fields)
                {
                    var fieldName = pair.Key;
                    var serializedFieldValue = JsonConvert.SerializeObject(pair.Value);

                    if (isUnique)
                    {
                        salesPhaseSieve.Add(fieldName, serializedFieldValue);
                    }
                    else
                    {
                        var previousSerializedFieldValue = salesPhaseSieve[fieldName];

                        if (!string.Equals(serializedFieldValue, previousSerializedFieldValue, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new GeneralExcelProcessingException($"Conflicting duplicate values for \"{fieldName}\" for combination: {supplier}/{availability}/{salesPhase}. Please avoid having duplicate columns in general.");
                        }
                    }
                }

                if (isUnique)
                {
                    distinctCombinations.Add(combination);
                }
                else
                {
                    AddWarning($"Duplicate identical combination defined for {supplier}/{availability}/{salesPhase}.");
                }
            }

            Combinations = distinctCombinations;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void PostProcess(List<AvailabilityCombination> rawCombinations)
        {
            //TODO: Investigate if needed.
            //FillMissingFields(rawCombinations);

            Combinations = DeMultiplexCombinations(rawCombinations);

            if (!Combinations.Any(x =>
                                    x.AccessSupplier == DefaultCombination.AccessSupplier
                                    && x.AvailabilityIndicator == DefaultCombination.AvailabilityIndicator
                                    && x.SalesPhase == DefaultCombination.SalesPhase
                                   ))
            {
                Combinations.Add(DefaultCombination);
            }

            DeDuplicateCombinations();
        }

        private void GenerateCombinations()
        {
            var rawCombinations = new List<AvailabilityCombination>();

            const int firstCombinationColumnIndex = CommonRoutines.RowTitleCellIndex + 1;
            var combinationColumnsCount = combinationColumns.Length;

            for (var i = firstCombinationColumnIndex; i < combinationColumnsCount; i++)
            {
                var columnValues = combinationColumns[i];
                var rowCount = columnValues.Length;

                var combination = new AvailabilityCombination()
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

                        case AvailabilityRulesRowTypes.OrderKind:
                            if (!Enum.TryParse<OrderKinds>(value, ignoreCase: true, out var orderKind))
                            {
                                throw new GeneralExcelProcessingException($"Could not parse \"{value}\" to a valid order kind.");
                            }
                            combination.OrderKind = orderKind;
                            break;

                        case AvailabilityRulesRowTypes.UIHint:
                            combination.UIHint = value;
                            break;

                        case AvailabilityRulesRowTypes.UIField:
                            var fieldTitle = interpretedRow.Values[CommonRoutines.RowTitleCellIndex];
                            SetupUIFieldRule(combination, fieldTitle, value);
                            break;
                    }
                }

                rawCombinations.Add(combination);
            }

            PostProcess(rawCombinations);
        }

        public void Interpret()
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
        }
    }
}
