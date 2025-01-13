namespace Light.Easy.Fibre.BusinessLogic.DataExtractors
{
    using Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition.Classes;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System;

    public class RowDefinitionExtractor
    {

        private const int AllowedValuesCellIndex = DataExtraction.RowTitleCellIndex + 1;

        private RowDefinition ExtractSingle(PreProcessedExcelRow row)
        {
            var rowDefinition = new RowDefinition();

            if (row.LastCellIndex > DataExtraction.RowTitleCellIndex)
            {
                var allowedValuesCell = row.Cells[AllowedValuesCellIndex];
                var allowedValuesCellText = allowedValuesCell.TextValue;

                if (DataExtraction.HasSpecificValue(allowedValuesCellText))
                {
                    var allowedValues = allowedValuesCellText.Split(DataExtraction.MultipleValuesMarker, StringSplitOptions.RemoveEmptyEntries);

                    rowDefinition.AllowedValues = allowedValues;
                }
            }

            return rowDefinition;
        }

        public RowsDefinition ExtractRowsDefinition(PreProcessedExcelSheet sourceWorkSheet)
        {
            var rowDefinitions = DataExtraction.ExtractFromWorksheet<RowDefinition>(sourceWorkSheet, (row) => ExtractSingle(row));

            var result = new RowsDefinition();

            result.RowDefinitions = rowDefinitions;

            return result;
        }
    }
}
