namespace Light.Easy.Fibre.Web.StaticResources
{
    using Light.Easy.Fibre.BusinessLogic.Processors;
    using Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition;
    using Light.Easy.Fibre.BusinessLogic.Processors.ParsingDefinition.Classes;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;
    using Newtonsoft.Json;

    public static class StaticResourcesShim
    {
        private const string FilePath = "StaticResources/";

        private const string RulesJson = FilePath + "tivano_fields_rules.json";
        private const string LogicXLSX = FilePath + "Fibre_logic.xlsx";
        private const string ParsingDefinitionXLSX = FilePath + "Fibre_parsing_definition.xlsx";

        public static AvailabilityResponse ReadRulesFromStaticJson()
        {
            var json = File.ReadAllText(RulesJson);

            var result = JsonConvert.DeserializeObject<AvailabilityResponse>(json);

            return result;
        }

        public static ParsingDefinition ReadParsingDefinitionFromStaticXLSX()
        {
            using (var fs = new FileStream(ParsingDefinitionXLSX, FileMode.Open, FileAccess.Read))
            {
                var preProcessor = new ExcelFilePreProcessor();

                var preProcessedXLSX = preProcessor.PreProcess(fs, ParsingDefinitionXLSX);

                var processor = new ParsingDefinitionProcessor();

                return processor.Process(preProcessedXLSX);

            }
        }
    }
}
