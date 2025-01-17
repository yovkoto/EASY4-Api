namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes
{
    public class UIFieldsMap
    {
        public Dictionary<string, UIFieldsMapItem> RowTitlesToUIFields { get; set; }

        public UIFieldsMap()
        {
            RowTitlesToUIFields = new Dictionary<string, UIFieldsMapItem>();
        }
    }
}
