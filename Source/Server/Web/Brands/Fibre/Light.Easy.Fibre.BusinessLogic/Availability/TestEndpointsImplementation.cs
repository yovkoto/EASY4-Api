namespace Light.Easy.Fibre.BusinessLogic.Availability
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook.Classes;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;
    using Newtonsoft.Json;

    public static class TestEndpointsImplementation
    {
        public static AvailabilityResponse ReadRulesFromStaticJson()
        {
            var json = File.ReadAllText(AvailabilityStaticResourcesShim.RulesJson);

            var result = JsonConvert.DeserializeObject<AvailabilityResponse>(json);

            return result;
        }

        public static AvailabilityRulesInterpreterConfig ReadAvailabilityRulesInterpreterConfigFromStaticXLSX()
        {
            using (var fs = new FileStream(AvailabilityStaticResourcesShim.RulesInterpreterConfigXLSX, FileMode.Open, FileAccess.Read))
            {
                var preProcessor = new ExcelWorkBookPreProcessor();

                var preProcessedWorkBook = preProcessor.PreProcess(fs, AvailabilityStaticResourcesShim.RulesInterpreterConfigXLSX);

                var processor = new AvailabilityRulesInterpreterConfigProcessor(preProcessedWorkBook);

                return processor.Process();
            }
        }

        public static AvailabilityRulesRows ReadAvailabilityRulesRowsFromStaticXLSX()
        {
            using (var fs = new FileStream(AvailabilityStaticResourcesShim.RulesXLSX, FileMode.Open, FileAccess.Read))
            {
                var preProcessor = new ExcelWorkBookPreProcessor();

                var preProcessedWorkBook = preProcessor.PreProcess(fs, AvailabilityStaticResourcesShim.RulesInterpreterConfigXLSX);

                var processor = new AvailabilityRulesRowsProcessor(preProcessedWorkBook);

                return processor.Process();
            }
        }

        private static AvailabilityRulesInterpreter GetStaticInterpreter()
        {
            var config = ReadAvailabilityRulesInterpreterConfigFromStaticXLSX();
            var ruleRows = ReadAvailabilityRulesRowsFromStaticXLSX();

            var result = new AvailabilityRulesInterpreter(config, ruleRows);

            result.Interpret();

            return result;
        }

        public static AvailabilityRulesRows TestInterpreterStaticXLSX()
        {
            var interpreter = GetStaticInterpreter();

            return interpreter.Interpret();
        }

        public static string[][] GetCombinationColumns()
        {
            var interpreter = GetStaticInterpreter();

            return interpreter.GetCombinationColumns();
        }

        public static AvailabilityResponse GetAvailabilityResponse()
        {
            var interpreter = GetStaticInterpreter();

            interpreter.Interpret();

            return interpreter.RetrieveResponse();
        }
    }
}
