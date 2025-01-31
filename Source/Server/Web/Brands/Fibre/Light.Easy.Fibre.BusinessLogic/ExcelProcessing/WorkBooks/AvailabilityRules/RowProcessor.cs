namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules.Classes;
    using Light.Easy.Fibre.Domain.Classes.Processing;
    using System.Collections.Generic;

    public class RowProcessor : ExcelRowProcessor<AvailabilityRulesRow>
    {
        public RowProcessor(PreProcessedExcelSheet workSheet, PreProcessedExcelRow row, string titleCell)
            : base(workSheet, row, titleCell) { }

        protected override Dictionary<int, IExcelCellProcessor[]> CellIndicesToCellProcessors { get; }

        protected override AvailabilityRulesRow Extract()
        {
            var result = new AvailabilityRulesRow();

            result.Values = Row.Cells.ConvertAll(cell => cell.TextValue).ToArray();

            return result;
        }
    }
}
