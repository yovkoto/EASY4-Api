namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes
{
    public class UIFieldControlRules
    {
        public Dictionary<string, UIFieldControlRule> RowTitlesToRules { get; set; }

        public UIFieldControlRules()
        {
            RowTitlesToRules = new Dictionary<string, UIFieldControlRule>();
        }
    }
}
