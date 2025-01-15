namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.WorkSheetExtractors;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System.Runtime.CompilerServices;

    public class AvailabilityRulesInterpreterConfigProcessor : ExcelWorkBookProcessorBase
    {
        private const string RowsWorksheetName = "Rows";
        private const string UIFieldsMapWorksheetName = "UI Fields Map";
        private const string ValueAliasesWorksheetName = "Value Aliases";
        private const string UIFieldControlRulesWorksheetName = "UI Field Control Rules";

        private AvailabilityRulesInterpreterConfig parsingDefinition;

        public AvailabilityRulesInterpreterConfigProcessor(PreProcessedExcelWorkBook sourceWorkBook)
            : base(sourceWorkBook) { }

        #region Validation routines

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ValidateDuplicateSheet(object property, string properWorksheetName, PreProcessedExcelSheet workSheet)
        {
            if (property != null)
            {
                throw new ExcelProcessingException($"Duplicate worksheet for: \"{properWorksheetName}\" (duplicate name: \"{workSheet.Name}\")");
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ValidateMissingSheet(object property, string properWorksheetName)
        {
            if (property == null)
            {
                throw new ExcelProcessingException($"Missing worksheet \"{properWorksheetName}\"");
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

            var extractor = new RowsDefinitionExtractor(sourceWorkSheet);
            var result = extractor.ExtractRowsDefinition();

            parsingDefinition.RowsDefinition = result;
        }

        private void ParseUIFieldsMap(PreProcessedExcelSheet sourceWorkSheet)
        {
            ValidateDuplicateSheet(parsingDefinition.UIFieldsMap, UIFieldsMapWorksheetName, sourceWorkSheet);

            var extractor = new UIFieldsMapExtractor(sourceWorkSheet);
            var result = extractor.ExtractUIFieldsMap();

            parsingDefinition.UIFieldsMap = result;
        }

        private void ParseValueAliasesMap(PreProcessedExcelSheet sourceWorkSheet)
        {
            ValidateDuplicateSheet(parsingDefinition.ValueAliasesMap, ValueAliasesWorksheetName, sourceWorkSheet);

            var extractor = new ValueAliasesMapExtractor(sourceWorkSheet);
            var result = extractor.ExtractValueAliasesMap();

            parsingDefinition.ValueAliasesMap = result;
        }

        private void ParseUIFieldControlRules(PreProcessedExcelSheet sourceWorkSheet)
        {
            ValidateDuplicateSheet(parsingDefinition.UIFieldControlRules, UIFieldControlRulesWorksheetName, sourceWorkSheet);

            var extractor = new UIFieldControlRulesExtractor(sourceWorkSheet);
            var result = extractor.ExtractUIFieldControlRules();


            parsingDefinition.UIFieldControlRules = result;
        }

        public AvailabilityRulesInterpreterConfig Process()
        {
            DeDuplicate();

            parsingDefinition = new AvailabilityRulesInterpreterConfig();

            foreach (var workSheet in sourceWorkBook.PreProcessedSheets)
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
