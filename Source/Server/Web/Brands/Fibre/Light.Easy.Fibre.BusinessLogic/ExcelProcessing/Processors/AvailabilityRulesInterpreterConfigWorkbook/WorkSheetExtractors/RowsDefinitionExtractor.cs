namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.WorkSheetExtractors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.Common;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System;

    public class RowsDefinitionExtractor
    {

        private const int AllowedValuesCellIndex = DataExtraction.RowTitleCellIndex + 1;

        private RowDefinition ExtractSingle(PreProcessedExcelRow row)
        {
            var result = new RowDefinition();

            if (row.LastCellIndex > DataExtraction.RowTitleCellIndex)
            {
                var allowedValuesCell = row.Cells[AllowedValuesCellIndex];
                var allowedValuesCellText = allowedValuesCell.TextValue;

                if (DataExtraction.HasSpecificValue(allowedValuesCellText))
                {
                    var allowedValues = allowedValuesCellText.Split(DataExtraction.MultipleValuesMarker, StringSplitOptions.RemoveEmptyEntries);

                    result.AllowedValues = allowedValues;
                }
            }

            return result;
        }

        public RowsDefinition ExtractRowsDefinition(PreProcessedExcelSheet sourceWorkSheet)
        {
            var rowDefinitions = DataExtraction.ExtractFromWorksheet(sourceWorkSheet, ExtractSingle);

            var result = new RowsDefinition();

            result.RowDefinitions = rowDefinitions;

            return result;
        }
    }
}
