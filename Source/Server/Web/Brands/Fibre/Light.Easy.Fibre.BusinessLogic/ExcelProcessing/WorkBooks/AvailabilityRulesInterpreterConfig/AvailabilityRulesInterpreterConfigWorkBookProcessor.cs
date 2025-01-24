namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.WorkSheeProcessors;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System.Runtime.CompilerServices;

    public class AvailabilityRulesInterpreterConfigWorkBookProcessor : ExcelWorkBookProcessorBase<AvailabilityRulesInterpreterConfig>
    {
        public const string RowsWorksheetName = "Rows";
        public const string UIFieldsMapWorksheetName = "UI Fields Map";
        public const string ValueAliasesWorksheetName = "Value Aliases";
        public const string UIFieldControlRulesWorksheetName = "UI Field Control Rules";

        public AvailabilityRulesInterpreterConfigWorkBookProcessor(PreProcessedExcelWorkBook sourceWorkBook)
            : base(sourceWorkBook) { }

        #region Validation routines

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ValidateDuplicateSheet(object property, string properWorksheetName, PreProcessedExcelSheet workSheet)
        {
            if (property != null)
            {
                throw new ExcelWorkSheetProcessingException($"Duplicate worksheet for: \"{properWorksheetName}\"", workSheet);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ValidateMissingSheet(object property, string properWorksheetName)
        {
            if (property == null)
            {
                throw new GeneralExcelProcessingException($"Missing worksheet \"{properWorksheetName}\"");
            }
        }

        protected override void ValidateResult()
        {
            ValidateMissingSheet(Result.RowsDefinition, RowsWorksheetName);
            ValidateMissingSheet(Result.UIFieldsMap, UIFieldsMapWorksheetName);
            ValidateMissingSheet(Result.ValueAliasesMap, ValueAliasesWorksheetName);
            ValidateMissingSheet(Result.UIFieldControlRules, UIFieldControlRulesWorksheetName);
        }

        #endregion Validation routines

        private void ParseRowsDefinition(PreProcessedExcelSheet sourceWorkSheet)
        {
            ValidateDuplicateSheet(Result.RowsDefinition, RowsWorksheetName, sourceWorkSheet);

            var extractor = new RowsDefinitionWorkSheetProcessor(sourceWorkSheet);
            var result = extractor.ExtractRowsDefinition();

            Result.RowsDefinition = result;
        }

        private void ParseUIFieldsMap(PreProcessedExcelSheet sourceWorkSheet)
        {
            ValidateDuplicateSheet(Result.UIFieldsMap, UIFieldsMapWorksheetName, sourceWorkSheet);

            var extractor = new UIFieldsMapWorkSheetProcessor(sourceWorkSheet);
            var result = extractor.ExtractUIFieldsMap();

            Result.UIFieldsMap = result;
        }

        private void ParseValueAliasesMap(PreProcessedExcelSheet sourceWorkSheet)
        {
            ValidateDuplicateSheet(Result.ValueAliasesMap, ValueAliasesWorksheetName, sourceWorkSheet);

            var extractor = new ValueAliasesMapWorkSheetProcessor(sourceWorkSheet);
            var result = extractor.ExtractValueAliasesMap();

            Result.ValueAliasesMap = result;
        }

        private void ParseUIFieldControlRules(PreProcessedExcelSheet sourceWorkSheet)
        {
            ValidateDuplicateSheet(Result.UIFieldControlRules, UIFieldControlRulesWorksheetName, sourceWorkSheet);

            var extractor = new UIFieldControlRulesWorkSheetProcessor(sourceWorkSheet);
            var result = extractor.ExtractUIFieldControlRules();

            Result.UIFieldControlRules = result;
        }

        protected override AvailabilityRulesInterpreterConfig InternalProcess()
        {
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

            return Result;
        }
    }
}
