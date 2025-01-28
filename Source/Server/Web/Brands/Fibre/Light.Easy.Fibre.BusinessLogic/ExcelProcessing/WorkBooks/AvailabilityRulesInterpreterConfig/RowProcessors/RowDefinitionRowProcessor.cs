namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.RowProcessors
{
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using System;
    using System.Linq;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System.Collections.Generic;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common.Enumerations;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.CellProcessors;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes;

    public class RowDefinitionRowProcessor : ExcelRowProcessor<RowDefinition>
    {
        private const int RowTypeCellIndex = CommonRoutines.RowTitleCellIndex + 1;
        private const int AllowedValuesCellIndex = RowTypeCellIndex + 1;
        private const int DiscardedCharactersCellIndex = AllowedValuesCellIndex + 1;

        private AllowedValuesProcessor allowedValuesProcessor = new AllowedValuesProcessor();

        protected override Dictionary<int, IExcelCellProcessor[]> CellIndicesToCellProcessors { get; }

        public RowDefinitionRowProcessor(PreProcessedExcelSheet workSheet, PreProcessedExcelRow row, string titleCell)
            : base(workSheet, row, titleCell)
        {
            CellIndicesToCellProcessors = new Dictionary<int, IExcelCellProcessor[]>()
                 {
                     { AllowedValuesCellIndex, new[]{ allowedValuesProcessor } }
                 };
        }

        protected override RowDefinition Extract()
        {
            var result = new RowDefinition();

            var rowTypeCell = Row.Cells[RowTypeCellIndex];
            var rowTypeCellText = rowTypeCell.TextValue;

            if (!Enum.TryParse<AvailabilityRulesRowTypes>(rowTypeCellText, out var combinationPropertyType))
            {
                throw new ExcelRowProcessingException($"Can not determine row type for value \"{rowTypeCellText}\"", Row);
            }

            result.RowType = combinationPropertyType;

            var allowedValues = allowedValuesProcessor.Result;

            result.AllowedValues = allowedValues?.ToArray();

            if (Row.LastCellIndex >= DiscardedCharactersCellIndex)
            {
                var discardedCharactersCell = Row.Cells[DiscardedCharactersCellIndex];
                var discardedCharactersCellText = discardedCharactersCell.TextValue;

                result.DiscardedCharacters = discardedCharactersCellText.ToArray();
            }

            return result;
        }
    }
}
