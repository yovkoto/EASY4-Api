namespace Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition.Classes
{
    public class UIFieldsMap
    {
        public Dictionary<string, string[]> RowTitlesToUIFields { get; set; }

        public UIFieldsMap()
        {
            RowTitlesToUIFields = new Dictionary<string, string[]>();
        }
    }
}
