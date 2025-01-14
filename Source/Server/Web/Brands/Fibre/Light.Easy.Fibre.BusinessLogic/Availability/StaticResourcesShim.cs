namespace Light.Easy.Fibre.BusinessLogic.Availability
{
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;
    using Newtonsoft.Json;

    public static class StaticResourcesShim
    {
        private const string FilePath = "StaticResources/";

        private const string RulesJson = FilePath + "tivano_fields_rules.json";
        private const string LogicXLSX = FilePath + "Fibre_logic.xlsx";
        private const string ParsingDefinitionsXLSX = FilePath + "Fibre_parsing_definitions.xlsx";

        public static AvailabilityResponse ReadRulesFromStaticJson()
        {
            var json = File.ReadAllText(RulesJson);

            var result = JsonConvert.DeserializeObject<AvailabilityResponse>(json);

            return result;
        }
    }
}
