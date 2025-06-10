namespace Light.Easy.Scim.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules
{
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules.Classes;
    using Light.Easy.Scim.Domain.Classes.Processing;

    public class WorkSheetProcessor : ExcelWorkSheetProcessor<AvailabilityRulesRow>
    {
        public WorkSheetProcessor(PreProcessedExcelSheet workSheet) : base(workSheet) { }

        protected override ExcelRowProcessor<AvailabilityRulesRow> RowProcessorFactory(PreProcessedExcelSheet workSheet, PreProcessedExcelRow row, string titleCell)
         => new RowProcessor(workSheet, row, titleCell);

        public AvailabilityRules ExtractRulesRows()
        {
            var rules = ExtractFromWorksheet();

            var result = new AvailabilityRules()
            {
                Rows = rules,
                ColumnCount = rules.First().ColumnCount
            };

            return result;
        }
    }
}
