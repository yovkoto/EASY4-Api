namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes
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
