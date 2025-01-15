namespace Light.Easy.Fibre.BusinessLogic.Availability
{
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;

    public static class AvailabilityStaticResourcesShim
    {
        public const string FilePath = "Data/";

        public const string RulesJson = FilePath + "tivano_fields_rules.json";
        public const string RulesXLSX = FilePath + "Fibre_logic.xlsx";
        public const string RulesInterpreterConfigXLSX = FilePath + "Fibre_availability_rules_interpreter_config.xlsx";

        private static object _lock = new object();

        private static AvailabilityResponse cachedResponse;

        public static AvailabilityResponse FibreAvailabilityRulesResponse
        {
            get
            {
                if (cachedResponse == null)
                {
                    lock (_lock)
                    {
                        if (cachedResponse == null)
                        {

                        }
                    }
                }

                return cachedResponse;
            }
        }

        //public static void 

    }
}
