namespace Light.Easy.Fibre.Web.StaticResources
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook.Classes;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;
    using Newtonsoft.Json;

    public static class StaticResourcesShim
    {
        private const string FilePath = "StaticResources/";

        private const string RulesJson = FilePath + "tivano_fields_rules.json";
        private const string RulesXLSX = FilePath + "Fibre_logic.xlsx";
        private const string ParsingDefinitionXLSX = FilePath + "Fibre_parsing_definition.xlsx";

        public static AvailabilityResponse ReadRulesFromStaticJson()
        {
            var json = File.ReadAllText(RulesJson);

            var result = JsonConvert.DeserializeObject<AvailabilityResponse>(json);

            return result;
        }

        public static AvailabilityRulesInterpreterConfig ReadRulesInterpreterConfigFromStaticXLSX()
        {
            using (var fs = new FileStream(ParsingDefinitionXLSX, FileMode.Open, FileAccess.Read))
            {
                var preProcessor = new ExcelWorkBookPreProcessor();

                var preProcessedXLSX = preProcessor.PreProcess(fs, ParsingDefinitionXLSX);

                var processor = new AvailabilityRulesInterpreterConfigProcessor();

                return processor.Process(preProcessedXLSX);
            }
        }

        public static AvailabilityRulesRows ReadAvailabilityRulesRowsFromStaticXLSX()
        {
            using (var fs = new FileStream(RulesXLSX, FileMode.Open, FileAccess.Read))
            {
                var preProcessor = new ExcelWorkBookPreProcessor();

                var preProcessedXLSX = preProcessor.PreProcess(fs, ParsingDefinitionXLSX);

                var processor = new AvailabilityRulesRowsProcessor();

                return processor.Process(preProcessedXLSX);
            }
        }
    }
}
