namespace Light.Easy.Fibre.BusinessLogic.Availability
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook.Classes;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses.Availability;

    public class AvailabilityRulesInterpreter
    {
        private readonly AvailabilityRulesInterpreterConfig interpreterConfig;
        private readonly AvailabilityRulesRows rows;

        public AvailabilityRulesInterpreter(AvailabilityRulesInterpreterConfig rulesInterpreterConfig, AvailabilityRulesRows rulesRows)
        {
            interpreterConfig = rulesInterpreterConfig;
            this.rows = rulesRows;
        }

        public List<Combination> ProcessRules()
        {
            var result = new List<Combination>();

            return result;
        }

    }
}
