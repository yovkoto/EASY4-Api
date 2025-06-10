namespace Light.Easy.Scim.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.CellProcessors
{
    using Light.Easy.Scim.BusinessLogic.ExcelProcessing.Common;

    public class AllowedValuesProcessor : ExcelCellProcessor<List<string>>
    {
        protected override List<string> Extract()
        {
            if (HasSpecificValue(CellText))
            {
                var allowedValues = CommonRoutines.DeMultiplex(CellText);

                return allowedValues.ToList();
            }

            return null;
        }
    }
}
