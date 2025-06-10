namespace Light.Easy.Scim.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.WorkSheeProcessors
{
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.Common.Enumerations;
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes;
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.RowProcessors;
    using Light.Easy.Scim.Domain.Classes.Processing;

    public class RowsDefinitionWorkSheetProcessor : ExcelWorkSheetProcessor<RowDefinition>
    {
        public RowsDefinitionWorkSheetProcessor(PreProcessedExcelSheet workSheet) : base(workSheet) { }

        protected override ExcelRowProcessor<RowDefinition> RowProcessorFactory(PreProcessedExcelSheet workSheet, PreProcessedExcelRow row, string titleCellValue)
            => new RowDefinitionRowProcessor(workSheet, row, titleCellValue);

        public RowsDefinition ExtractRowsDefinition()
        {
            var rowDefinitions = ExtractFromWorksheet();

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
