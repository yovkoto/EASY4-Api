namespace Light.Easy.Scim.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.RowProcessors
{
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes;
    using Light.Easy.Scim.Domain.Classes.Processing;
    using System.Collections.Generic;

    public class ValueAliasRowProcessor : ExcelRowProcessor<ValueAlias>
    {
        private const int MasterValueCellIndex = CommonRoutines.RowTitleCellIndex + 1;

        public ValueAliasRowProcessor(PreProcessedExcelSheet workSheet, PreProcessedExcelRow row, string titleCell)
            : base(workSheet, row, titleCell) { }

        protected override Dictionary<int, IExcelCellProcessor[]> CellIndicesToCellProcessors { get; }

        protected override ValueAlias Extract()
        {
            var masterValue = Row.Cells[MasterValueCellIndex].TextValue;

            var result = new ValueAlias()
            {
                MasterValue = masterValue,
                AliasValue = TitleCell
            };

            return result;
        }
    }
}
