namespace Light.Easy.Fibre.BusinessLogic.DataExtractors
{
    using Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition.Classes;
    using Light.Easy.Fibre.Domain.Classes.Processing;

    public class ValueAliasesMapExtractor
    {
        private const int masterValueCellIndex = DataExtraction.RowTitleCellIndex + 1;

        private ValueAlias ExtractSingle(PreProcessedExcelRow row)
        {
            var masterValue = row.Cells[masterValueCellIndex].TextValue;

            var alias = new ValueAlias()
            {
                MasterValue = masterValue
            };

            return alias;
        }

        public ValueAliasesMap ExtractValueAliasesMap(PreProcessedExcelSheet sourceWorkSheet)
        {
            var extracted =
                DataExtraction.ExtractFromWorksheet<ValueAlias>(
                                                                    sourceWorkSheet,
                                                                    (row) => ExtractSingle(row),
                                                                    (item, title) =>
                                                                    { item.AliasValue = title; }
                                                                );

            var result = new ValueAliasesMap();
            result.AliasValuesToMasterValues = extracted.ToDictionary(item => item.AliasValue, item => item);

            return result;
        }
    }
}
