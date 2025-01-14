namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.WorkSheetExtractors;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System.Runtime.CompilerServices;

    public class AvailabilityRulesInterpreterConfigProcessor
    {
        private const string RowsWorksheetName = "Rows";
        private const string UIFieldsMapWorksheetName = "UI Fields Map";
        private const string ValueAliasesWorksheetName = "Value Aliases";
        private const string UIFieldControlRulesWorksheetName = "UI Field Control Rules";

        private AvailabilityRulesInterpreterConfig parsingDefinition;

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
            ValidateDuplicateSheet(parsingDefinition.RowsDefinition, RowsWorksheetName, sourceWorkSheet);

            var extractor = new RowsDefinitionExtractor();
            var result = extractor.ExtractRowsDefinition(sourceWorkSheet);

            parsingDefinition.RowsDefinition = result;
        }

        private void ParseUIFieldsMap(PreProcessedExcelSheet sourceWorkSheet)
        {
            ValidateDuplicateSheet(parsingDefinition.UIFieldsMap, UIFieldsMapWorksheetName, sourceWorkSheet);

            var extractor = new UIFieldsMapExtractor();
            var result = extractor.ExtractUIFieldsMap(sourceWorkSheet);

            parsingDefinition.UIFieldsMap = result;
        }

        private void ParseValueAliasesMap(PreProcessedExcelSheet sourceWorkSheet)
        {
            ValidateDuplicateSheet(parsingDefinition.ValueAliasesMap, ValueAliasesWorksheetName, sourceWorkSheet);

            var extractor = new ValueAliasesMapExtractor();
            var result = extractor.ExtractValueAliasesMap(sourceWorkSheet);

            parsingDefinition.ValueAliasesMap = result;
        }

        private void ParseUIFieldControlRules(PreProcessedExcelSheet sourceWorkSheet)
        {
            ValidateDuplicateSheet(parsingDefinition.UIFieldControlRules, UIFieldControlRulesWorksheetName, sourceWorkSheet);

            var extractor = new UIFieldControlRulesExtractor();
            var result = extractor.ExtractUIFieldControlRules(sourceWorkSheet);


            parsingDefinition.UIFieldControlRules = result;
        }

        public AvailabilityRulesInterpreterConfig Process(PreProcessedExcelFile source)
        {
            parsingDefinition = new AvailabilityRulesInterpreterConfig();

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
