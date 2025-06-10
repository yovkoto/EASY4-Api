namespace Light.Easy.Scim.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes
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
