namespace Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;

    public class AvailabilityRulesInterpreterConfig : ProcessedWorkbookBase
    {
        public RowsDefinition RowsDefinition { get; set; }
        public UIFieldsMap UIFieldsMap { get; set; }
        public ValueAliasesMap ValueAliasesMap { get; set; }
        public UIFieldControlRules UIFieldControlRules { get; set; }
    }
}
