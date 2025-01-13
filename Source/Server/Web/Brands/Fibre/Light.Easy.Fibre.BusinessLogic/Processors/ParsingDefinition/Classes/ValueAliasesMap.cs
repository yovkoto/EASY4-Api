namespace Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition.Classes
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
