namespace Light.Easy.Fibre.BusinessLogic.Availability
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesInterpreterConfigWorkbook.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook.Classes;
    using Light.Easy.Fibre.Domain.Classes.DTO.Responses;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Processors.AvailabilityRulesWorkbook;
    using System.Runtime.CompilerServices;

    public static class AvailabilityStaticResourcesShim
    {
        public const string FilePath = "Data/";

        public const string RulesJson = FilePath + "tivano_fields_rules.json";
        public const string RulesXLSX = FilePath + "Fibre_logic.xlsx";
        public const string RulesInterpreterConfigXLSX = FilePath + "Fibre_availability_rules_interpreter_config.xlsx";

        private static object _lock = new object();

        private static AvailabilityResponse cachedFibreAvailabilityRulesResponse;

        private static AvailabilityRulesInterpreterConfig interpreterConfig;
        private static AvailabilityRulesRows rulesRows;

        public static AvailabilityResponse CachedFibreAvailabilityRulesResponse
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                if (cachedFibreAvailabilityRulesResponse == null)
                {
                    lock (_lock)
                    {
                        if (cachedFibreAvailabilityRulesResponse == null)
                        {
                            cachedFibreAvailabilityRulesResponse = GenerateAvailabilityResponse();
                        }
                    }
                }

                return cachedFibreAvailabilityRulesResponse;
            }
        }

        public static AvailabilityRulesInterpreterConfig InterpreterConfig
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                if (interpreterConfig == null)
                {
                    lock (_lock)
                    {
                        if (interpreterConfig == null)
                        {
                            interpreterConfig = ReadAvailabilityRulesInterpreterConfigFromStaticXLSX();
                        }
                    }
                }

                return interpreterConfig;
            }
        }

        public static AvailabilityRulesRows RulesRows
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                if (rulesRows == null)
                {
                    lock (_lock)
                    {
                        if (rulesRows == null)
                        {
                            rulesRows = ReadAvailabilityRulesRowsFromStaticXLSX();
                        }
                    }
                }

                return rulesRows;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static AvailabilityResponse GenerateAvailabilityResponse()
        {
            lock (_lock)
            {
                var interpreter = new AvailabilityRulesInterpreter(InterpreterConfig, RulesRows);

                interpreter.Interpret();

                return interpreter.GenerateAvailabilityResponse();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static AvailabilityRulesInterpreterConfig ReadAvailabilityRulesInterpreterConfigFromStaticXLSX()
        {
            lock (_lock)
            {
                using (var fs = new FileStream(RulesInterpreterConfigXLSX, FileMode.Open, FileAccess.Read))
                {
                    var preProcessor = new ExcelWorkBookPreProcessor();

                    var preProcessedWorkBook = preProcessor.PreProcess(fs, RulesInterpreterConfigXLSX);

                    var processor = new AvailabilityRulesInterpreterConfigProcessor(preProcessedWorkBook);

                    return processor.Process();
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static AvailabilityRulesRows ReadAvailabilityRulesRowsFromStaticXLSX()
        {
            lock (_lock)
            {
                using (var fs = new FileStream(RulesXLSX, FileMode.Open, FileAccess.Read))
                {
                    var preProcessor = new ExcelWorkBookPreProcessor();

                    var preProcessedWorkBook = preProcessor.PreProcess(fs, RulesInterpreterConfigXLSX);

                    var processor = new AvailabilityRulesRowsProcessor(preProcessedWorkBook);

                    return processor.Process();
                }
            }
        }
    }
}
