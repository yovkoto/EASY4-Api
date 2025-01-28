namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;

    public class AvailabilityRules : ProcessedWorkbookBase
    {
        public List<AvailabilityRulesRow> Rows { get; set; }

        public int ColumnCount { get; set; }
    }
}
