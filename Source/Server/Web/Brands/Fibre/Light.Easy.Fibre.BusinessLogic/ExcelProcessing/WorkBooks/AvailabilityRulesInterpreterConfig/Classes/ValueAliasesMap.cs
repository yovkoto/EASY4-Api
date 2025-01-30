namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes
{
    public class ValueAliasesMap
    {
        public Dictionary<string, ValueAlias> AliasValuesToMasterValues { get; set; }

        public ValueAliasesMap()
        {
            AliasValuesToMasterValues = new Dictionary<string, ValueAlias>();
        }
    }
}
