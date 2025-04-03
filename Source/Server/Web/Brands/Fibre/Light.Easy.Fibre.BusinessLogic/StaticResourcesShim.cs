namespace Light.Easy.Fibre.BusinessLogic
{
    using System.Runtime.CompilerServices;
    using Light.Easy.Fibre.Domain.Enumerations;
    using Light.Easy.Fibre.Domain.Classes.Exceptions;
    using System.IO.Compression;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig.Classes;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.Common;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRulesInterpreterConfig;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing.WorkBooks.AvailabilityRules;
    using Newtonsoft.Json;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics.AvailabilityCombinations;

    public static class StaticResourcesShim
    {
        private const string PreviousFileNameTimeStampFormatString = "yyyy_MM_dd_HH-mm-ss-fff";

        private const string PreviousVersionsFilePath = FilePath + "Previous/";
        private const string CompressedFileExtenstion = "gz";

        private const string AvailabilityRulesWorkBookFileName = "Fibre_availability_rules.xlsx";
        private const string AvailabilityRulesInterpreterConfigWorkBookFileName = "Fibre_availability_rules_interpreter_config.xlsx";

        public const string FilePath = "Data/";
        public const string RulesJson = FilePath + "tivano_fields_rules.json";
        public const string TranslationsJson = FilePath + "translations.json";

        private static readonly Dictionary<WorkBookTypes, string> WorkBookTypesToFileNames
            = new Dictionary<WorkBookTypes, string>()
            {
                { WorkBookTypes.AvailabilityRulesInterpreterConfig, AvailabilityRulesInterpreterConfigWorkBookFileName },
                { WorkBookTypes.AvailabilityRules, AvailabilityRulesWorkBookFileName }
            };

        private static object _lock = new object();
        private static object _lockStaticJson = new object();

        private static List<AvailabilityCombination> cachedAvailabilityCombinations;
        private static AvailabilityRulesInterpreterConfig cachedInterpreterConfig;
        private static AvailabilityRules cachedRulesRows;
        private static byte[] cachedInterpretedRulesXLSXBytes;

        public static List<AvailabilityCombination> CachedAvailabilityCombinations
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                if (cachedAvailabilityCombinations == null)
                {
                    lock (_lock)
                    {
                        if (cachedAvailabilityCombinations == null)
                        {
                            cachedAvailabilityCombinations = GenerateAvailabilityCombinations();
                        }
                    }
                }

                return cachedAvailabilityCombinations;
            }
        }

        public static AvailabilityCombinationsResponse ReadRulesFromStaticJson()
        {
            lock (_lockStaticJson)
            {
                var json = File.ReadAllText(RulesJson);


                var result = JsonConvert.DeserializeObject<AvailabilityCombinationsResponse>(json);

                return result;
            }
        }

        public static AvailabilityRulesInterpreterConfig CachedInterpreterConfig
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                if (cachedInterpreterConfig == null)
                {
                    lock (_lock)
                    {
                        if (cachedInterpreterConfig == null)
                        {
                            cachedInterpreterConfig = ReadAvailabilityRulesInterpreterConfigFromStaticXLSX();
                        }
                    }
                }

                return cachedInterpreterConfig;
            }
        }

        public static AvailabilityRules CachedRulesRows
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                if (cachedRulesRows == null)
                {
                    lock (_lock)
                    {
                        if (cachedRulesRows == null)
                        {
                            cachedRulesRows = ReadAvailabilityRulesRowsFromStaticXLSX();
                        }
                    }
                }

                return cachedRulesRows;
            }
        }

        public static byte[] CachedInterpretedRulesXLSXBytes
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                if (cachedInterpretedRulesXLSXBytes == null)
                {
                    lock (_lock)
                    {
                        if (cachedInterpretedRulesXLSXBytes == null)
                        {
                            cachedInterpretedRulesXLSXBytes = GenerateCachedInterpretedRulesXLSXBytes();
                        }
                    }
                }

                return cachedInterpretedRulesXLSXBytes;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static string GetWorkBookFileName(WorkBookTypes type)
        {
            if (WorkBookTypesToFileNames.ContainsKey(type))
            {
                return WorkBookTypesToFileNames[type];
            }

            throw new Exception($"Work book type \"{type}\" not supported.");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static string GetWorkBookFilePathAndName(WorkBookTypes type)
        {
            var fileName = GetWorkBookFileName(type);

            return Path.Combine(FilePath, fileName);

        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void ValidatePotentialAvailabilityCombinations(List<AvailabilityCombination> combinations)
        {
            if (combinations == null)
            {
                throw new GeneralExcelProcessingException("Resulting endpoint response would be null, aborting workbook substitution.");
            }

            // More checks can be added here when/if needed.
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static byte[] GZip(byte[] inputBytes)
        {
            using (var resultStream = new MemoryStream())
            {
                using (var gzStream = new GZipStream(resultStream, CompressionMode.Compress))
                {
                    gzStream.Write(inputBytes, 0, inputBytes.Length);
                    gzStream.Close();

                    var result = resultStream.ToArray();

                    return result;
                }
            }
        }

        /// <summary>
        /// Apply locking in the <b>CALLING</b> method.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void ThreadUnsafeClearCache()
        {
            cachedAvailabilityCombinations = null;
            cachedInterpreterConfig = null;
            cachedRulesRows = null;
            cachedInterpretedRulesXLSXBytes = null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static List<AvailabilityCombination> GenerateAvailabilityCombinations(
                                                                                        AvailabilityRulesInterpreterConfig interpreterConfig,
                                                                                        AvailabilityRules rulesRows
                                                                                     )
        {
            var interpreter = new AvailabilityRulesInterpreter(interpreterConfig, rulesRows);

            interpreter.Interpret();

            return interpreter.Combinations;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static List<AvailabilityCombination> GenerateAvailabilityCombinations()
        {
            lock (_lock)
            {
                return GenerateAvailabilityCombinations(CachedInterpreterConfig, CachedRulesRows);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static AvailabilityRulesInterpreterConfig ReadAvailabilityRulesInterpreterConfig(Stream stream)
        {
            var preProcessor = new ExcelWorkBookPreProcessor();

            var preProcessedWorkBook = preProcessor.PreProcess(stream);

            var processor = new AvailabilityRulesInterpreterConfigWorkBookProcessor(preProcessedWorkBook);

            return processor.Process();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static AvailabilityRules ReadAvailabilityRulesRows(Stream stream)
        {
            var preProcessor = new ExcelWorkBookPreProcessor();

            var preProcessedWorkBook = preProcessor.PreProcess(stream);

            var processor = new AvailabilityRulesWorkBookProcessor(preProcessedWorkBook);

            var result = processor.Process();

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static string ToWorkBookWarning(WorkBookTypes workBookType, string text)
        {
            return $"[{workBookType}]: {text}";
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static List<string> ToWorkBookWarnings(WorkBookTypes workBookType, List<string> warnings)
        {
            return warnings.ConvertAll(x => ToWorkBookWarning(workBookType, x));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static List<string> GenerateWarnings(AvailabilityRulesInterpreterConfig interpreterConfig, AvailabilityRules availabilityRulesRows)
        {
            var result = new List<string>();

            var interpreterConfigWarnings = interpreterConfig.Warnings;
            var rulesWarnings = availabilityRulesRows.Warnings;

            result.AddRange(ToWorkBookWarnings(WorkBookTypes.AvailabilityRulesInterpreterConfig, interpreterConfigWarnings));
            result.AddRange(ToWorkBookWarnings(WorkBookTypes.AvailabilityRules, rulesWarnings));

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static AvailabilityRulesInterpreterConfig ReadAvailabilityRulesInterpreterConfigFromStaticXLSX()
        {
            var fileName = GetWorkBookFilePathAndName(WorkBookTypes.AvailabilityRulesInterpreterConfig);

            lock (_lock)
            {
                using (var fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
                {
                    return ReadAvailabilityRulesInterpreterConfig(fs);
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static AvailabilityRules ReadAvailabilityRulesRowsFromStaticXLSX()
        {
            var fileName = GetWorkBookFilePathAndName(WorkBookTypes.AvailabilityRules);

            lock (_lock)
            {
                using (var fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
                {
                    return ReadAvailabilityRulesRows(fs);
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static byte[] GenerateCachedInterpretedRulesXLSXBytes()
        {
            var interpreter = new AvailabilityRulesInterpreter(CachedInterpreterConfig, CachedRulesRows);

            interpreter.Interpret();

            return interpreter.GenerateInterpretedRowsXLSXBytes();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string GetFileNameTimeStamp()
        {
            return DateTime.Now.ToString(PreviousFileNameTimeStampFormatString);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SwapWorkbook(WorkBookTypes workBookType, byte[] workBookBytes, out List<string> warnings)
        {
            var fileName = GetWorkBookFileName(workBookType);
            var filePathAndName = GetWorkBookFilePathAndName(workBookType);

            var timeStampString = GetFileNameTimeStamp();
            var previousFileName = $"{timeStampString}_{fileName}.{CompressedFileExtenstion}";

            var previousFilePathAndName = Path.Combine(PreviousVersionsFilePath, previousFileName);

            lock (_lock)
            {
                //1. Attempt to reconstruct the response to validate that the uploaded workbook doesn't break the endpoint.
                AvailabilityRulesInterpreterConfig interpreterConfig;
                AvailabilityRules rulesRows;

                using (var ms = new MemoryStream(workBookBytes))
                {
                    //Clear the cache to provide a workaround for a theoretical deadlock scenario (a potential conflict between the 
                    //interpreter config & the rules which needs both to be updated. In such case, one of them will be uploaded in Azure, while the other - via the endpoint.)
                    ThreadUnsafeClearCache();

                    if (workBookType == WorkBookTypes.AvailabilityRulesInterpreterConfig)
                    {
                        interpreterConfig = ReadAvailabilityRulesInterpreterConfig(ms);
                        rulesRows = CachedRulesRows;
                    }
                    else
                    {
                        interpreterConfig = CachedInterpreterConfig;
                        rulesRows = ReadAvailabilityRulesRows(ms);
                    }

                    var testResponse = GenerateAvailabilityCombinations(interpreterConfig, rulesRows);

                    ValidatePotentialAvailabilityCombinations(testResponse);

                    warnings = GenerateWarnings(interpreterConfig, rulesRows);

                    //2. Backup the existing XLSX

                    //Ensure the backup directory exists
                    if (!Directory.Exists(PreviousVersionsFilePath))
                    {
                        Directory.CreateDirectory(PreviousVersionsFilePath);
                    }

                    //Compress & persist the previous file
                    var currentBytes = File.ReadAllBytes(filePathAndName);
                    var compressedBytes = GZip(currentBytes);
                    File.WriteAllBytes(previousFilePathAndName, compressedBytes);

                    //3. Overwrite the existing XLSX
                    File.WriteAllBytes(filePathAndName, workBookBytes);

                    //4. Clear the cache
                    ThreadUnsafeClearCache();
                }
            }
        }
    }
}
