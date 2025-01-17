namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common.Enumerations;

    public class RowsDefinition
    {
        public List<RowDefinition> RowDefinitions { get; set; }

        public Dictionary<string, AvailabilityRulesRowTypes> CellTitlesToRowTypes { get; set; }

        public RowsDefinition()
        {
            RowDefinitions = new List<RowDefinition>();
            CellTitlesToRowTypes = new Dictionary<string, AvailabilityRulesRowTypes>();
        }
    }
}
