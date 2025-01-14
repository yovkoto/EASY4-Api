namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes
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
