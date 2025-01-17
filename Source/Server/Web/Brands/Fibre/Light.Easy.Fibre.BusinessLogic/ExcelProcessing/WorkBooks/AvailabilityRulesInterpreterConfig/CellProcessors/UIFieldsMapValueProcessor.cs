namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.CellProcessors
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;

    public class UIFieldsMapValueProcessor : ExcelCellProcessor<List<string>>
    {
        protected override List<string> Extract()
        {
            var fields = CommonRoutines.DeMultiplex(CellText);

            return fields.ToList();
        }
    }
}
