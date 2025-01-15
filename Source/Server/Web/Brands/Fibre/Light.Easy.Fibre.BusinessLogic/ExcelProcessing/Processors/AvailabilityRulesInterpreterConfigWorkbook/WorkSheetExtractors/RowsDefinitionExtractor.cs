namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.WorkSheetExtractors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common.Enumerations;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System;

    public class RowsDefinitionExtractor : RowExtractorBase<RowDefinition>
    {
        private const int RowTypeCellIndex = RowTitleCellIndex + 1;
        private const int AllowedValuesCellIndex = RowTypeCellIndex + 1;
        private const int DiscardedCharactersCellIndex = AllowedValuesCellIndex + 1;

        public RowsDefinitionExtractor(PreProcessedExcelSheet workSheet)
            : base(workSheet) { }

        protected override RowDefinition Extract(PreProcessedExcelRow row)
        {
            var result = new RowDefinition();

            var rowTypeCell = row.Cells[RowTypeCellIndex];
            var rowTypeCellText = rowTypeCell.TextValue;

            if (!Enum.TryParse<AvailabilityRulesRowTypes>(rowTypeCellText, out var combinationPropertyType))
            {
                throw new ExcelProcessingException($"Can not determine row type for value \"{rowTypeCellText}\"");
            }

            result.RowType = combinationPropertyType;

            var allowedValuesCell = row.Cells[AllowedValuesCellIndex];
            var allowedValuesCellText = allowedValuesCell.TextValue;

            if (base.HasSpecificValue(allowedValuesCellText))
            {
                var allowedValues = CommonRoutines.DeMultiplex(allowedValuesCellText);

                result.AllowedValues = allowedValues;
            }

            if (row.LastCellIndex >= DiscardedCharactersCellIndex)
            {
                var discardedCharactersCell = row.Cells[DiscardedCharactersCellIndex];
                var discardedCharactersCellText = discardedCharactersCell.TextValue;

                result.DiscardedCharacters = discardedCharactersCellText.ToArray();
            }

            return result;
        }

        public RowsDefinition ExtractRowsDefinition()
        {
            var rowDefinitions = base.ExtractFromWorksheet();

            var cellTitlesToRowTypes = new Dictionary<string, AvailabilityRulesRowTypes>();
            foreach (var rowDefinition in rowDefinitions)
            {
                cellTitlesToRowTypes.Add(rowDefinition.RowInfo.Title, rowDefinition.RowType);
            }

            var result = new RowsDefinition
            {
                RowDefinitions = rowDefinitions,
                CellTitlesToRowTypes = cellTitlesToRowTypes
            };

            return result;
        }
    }
}
