using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

<#+
public static class ConfigurationBuilder
{
    //TODO: Try to combine these two via generics and/or reflection.
    private static EasyEnvironments[] ValidEnvironments
        =  //T4 engine doesn't pick up the Generic form of GetValues() for some reason.
        ((EasyEnvironments[])Enum.GetValues(typeof(EasyEnvironments))).Where(x => x != EasyEnvironments.ALL).ToArray();

    private static ConfigurationTypes[] ValidConfigurationTypes
       =  //T4 engine doesn't pick up the Generic form of GetValues() for some reason.
       ((ConfigurationTypes[])Enum.GetValues(typeof(ConfigurationTypes))).Where(x => x != ConfigurationTypes.ALL).ToArray();

    private static EasyEnvironments[] ToEnvironments(EasyEnvironments[] original)
        => original.Any(x => x == EasyEnvironments.ALL)
                ? ValidEnvironments
                : original;

    private static string[] PreProcessConfigSection(string rawSection)
    {
        return
                rawSection
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
                .Where(x => !string.IsNullOrWhiteSpace(x) && !x.Trim().StartsWith("#"))
                .ToArray();
    }

    private static string[] SplitTrim(string rawValue, char[] separators)
     =>
        rawValue
                .Split(separators, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToArray();

    private static T[] GetEnumValues<T>(string rawValue)
    =>
        rawValue
                .Trim()
                .Split([','], StringSplitOptions.RemoveEmptyEntries)
                .Select(x => (T)Enum.Parse(typeof(T), x.Trim(), ignoreCase: true))
                .ToArray();

    private static string[] SplitToColumnValues(string rawLine)
    {
        return rawLine.Split(['\t'], StringSplitOptions.RemoveEmptyEntries);
    }

    //These two methods might be merged in one via generics + reflection... TODO.
    private static EasyEnvironments[] ExtractEnvironmentsFromString(string rawValue)
    {
        var result = GetEnumValues<EasyEnvironments>(rawValue);

        if (result.Any(x => x == EasyEnvironments.ALL))
        {
            return [EasyEnvironments.ALL];
        }

        return result;
    }

    private static ConfigurationTypes[] ExtractConfigurationTypesFromString(string rawValue)
    {
        var result = GetEnumValues<ConfigurationTypes>(rawValue);

        if (result.Any(x => x == ConfigurationTypes.ALL))
        {
            return [ConfigurationTypes.ALL];
        }

        return result;
    }

    private static List<MicroserviceConfigurationRow> ParseMicroserviceConfiguration(string rawSection)
    {
        var preProcessed = PreProcessConfigSection(rawSection);

        var result = new List<MicroserviceConfigurationRow>();

        foreach (var line in preProcessed)
        {
            var properties = SplitToColumnValues(line);

            var portStr = properties[1];

            var config = new MicroserviceConfigurationRow()
            {
                ContainerName = properties[0],
                Port = portStr == "NONE" ? null : int.Parse(properties[1]),
                Environments = ExtractEnvironmentsFromString(properties[2]),
                ApiProject = properties[3]
            };

            result.Add(config);
        }

        return result;
    }

    private static List<EnvironmentConfigurationInfo> ParseEnvironmentConfiguration(string rawSection)
    {
        var preProcessed = PreProcessConfigSection(rawSection);

        var result = new List<EnvironmentConfigurationInfo>();

        foreach (var line in preProcessed)
        {
            var properties = SplitToColumnValues(line);

            var config = new EnvironmentConfigurationInfo()
            {
                Environment = (EasyEnvironments)Enum.Parse(typeof(EasyEnvironments), properties[0], ignoreCase: true),
                DeploymentYamlDestination = properties[1],
                DockerComposeDestination = properties[2],
                IngressDeploymentDestination = properties[3],
                ContainersDestination = properties[4]
            };

            result.Add(config);
        }

        return result;
    }

    private static ParsedPerEnvronmentConfiguration ParsePerEnvironmentContainerConfigurations(string rawSection)
    {
        var result = new ParsedPerEnvronmentConfiguration();

        var configRows = new List<PerEnvironmentConfigurationRow>();

        var preProcessed = PreProcessConfigSection(rawSection);

        var count = preProcessed.Length;

        for (var i = 0; i < count; i++)
        {
            var line = preProcessed[i];

            var columnValues = SplitToColumnValues(line);

            var rowTitle = columnValues[0].Trim();

            if (rowTitle.StartsWith("Container_Values"))
            {
                var columns = SplitTrim(line, ['|']).ToList();
                columns.RemoveAt(0); //get rid of the row title.

                result.Containers = columns.ToArray();

                continue;
            }

            var customValuesSB = new StringBuilder();
            var columnsCount = columnValues.Length;

            for (var j = 3; j < columnsCount; j++)
            {
                customValuesSB.Append(columnValues[j] + " ");
            }

            var parsedRow = new PerEnvironmentConfigurationRow()
            {
                RowTitle = rowTitle,
                Environments = ExtractEnvironmentsFromString(columnValues[1]),
                DefaultValue = columnValues[2].Trim(),
                CustomValues = SplitTrim(customValuesSB.ToString(), ['\t', ' '])
            };

            configRows.Add(parsedRow);
        }

        result.ConfigurationRows = configRows;

        return result;
    }

    private static void BindPerEnvironmentConfigs(
                                                    ParsedPerEnvronmentConfiguration perEnvConfig,
                                                    ConfigurationInfo configuration
                                                 )
    {
        foreach (var row in perEnvConfig.ConfigurationRows)
        {
            var rowTitle = row.RowTitle;
            var rowEnvs = row.Environments;
            var defaultValue = row.DefaultValue;
            var customValues = row.CustomValues;

            var environments = ToEnvironments(rowEnvs);

            foreach (var currentEnvironment in environments)
            {
                var currentEnvConfig = configuration.EnvironmentsConfiguration.SingleOrDefault(x => x.Environment == currentEnvironment);

                if (currentEnvConfig != null)
                {
                    foreach (var msConfigInfo in currentEnvConfig.MicroservicesConfiguration)
                    {
                        var containerName = msConfigInfo.ContainerName;

                        var valueIndexForContainer = Array.IndexOf(perEnvConfig.Containers, containerName);

                        var valueForContainerStr = valueIndexForContainer > 0
                            ? row.CustomValues[valueIndexForContainer - 1] //account for the title row
                            : defaultValue;

                        if (valueForContainerStr == "*")
                        {
                            valueForContainerStr = defaultValue;
                        }

                        switch (rowTitle)
                        {
                            case "Configuration_Types":
                                msConfigInfo.ApplicableConfigurationTypes = ExtractConfigurationTypesFromString(valueForContainerStr);
                                break;

                            case "Container:URL":
                                msConfigInfo.ContainerURL = valueForContainerStr;
                                break;

                            case "Ingress:Service_Name":
                                msConfigInfo.IngressSettings.ServiceName = valueForContainerStr;
                                break;
                            case "Ingress:Port_Type":
                                msConfigInfo.IngressSettings.PortType = valueForContainerStr;
                                break;
                            case "Ingress:Hosts":
                                msConfigInfo.IngressSettings.Hosts = SplitTrim(valueForContainerStr, [',']);
                                break;
                            case "Ingress:Paths":
                                var perHostPaths = SplitTrim(valueForContainerStr, ['|']);

                                var perHostPathsCount = perHostPaths.Length;

                                msConfigInfo.IngressSettings.Paths = new string[perHostPathsCount][];

                                for (var i = 0; i < perHostPathsCount; i++)
                                {
                                    var paths = SplitTrim(perHostPaths[i], [',']);

                                    msConfigInfo.IngressSettings.Paths[i] = paths;
                                }
                                break;
                            case "Ingress:Path_Type":
                                msConfigInfo.IngressSettings.PathType = valueForContainerStr;
                                break;

                            case "Ingress:Add_Localhost_To_CORS":
                                msConfigInfo.IngressSettings.AddLocalhostToCORS = bool.Parse(valueForContainerStr);
                                break;

                            case "Replicas":
                                msConfigInfo.Replicas = int.Parse(valueForContainerStr);
                                break;
                            case "Memory_Mi":
                                msConfigInfo.MemoryMi = int.Parse(valueForContainerStr);
                                break;
                            case "Data_Mount_Path":
                                msConfigInfo.DataMountPath = valueForContainerStr;
                                break;


                            case "Readiness_Probe:Failure_Threshold":
                                msConfigInfo.ReadinessProbeSettings.FailureThreshold = int.Parse(valueForContainerStr);
                                break;
                            case "Readiness_Probe:Timeout_Seconds":
                                msConfigInfo.ReadinessProbeSettings.TimeoutSeconds = int.Parse(valueForContainerStr);
                                break;
                            default:
                                throw new Exception($"No mapping known for {rowTitle}");
                        }
                    }
                }
            }
        }
    }

    private static Dictionary<string, List<string>> ParseDataSourceConfiguration(string rawSection)
    {
        var result = new Dictionary<string, List<string>>();

        var preProcessed = PreProcessConfigSection(rawSection);

        foreach (var line in preProcessed)
        {
            var values = SplitTrim(line, ['\t']);

            var dataSourceName = values[0];
            var containers = SplitTrim(values[1], [',']);

            foreach (var container in containers)
            {
                if (!result.ContainsKey(container))
                {
                    result.Add(container, new List<string>());
                }

                result[container].Add(dataSourceName);
            }
        }

        return result;
    }

    public static ConfigurationInfo BuildConfiguration(
                                                        string msConfigSection,
                                                        string envConfigSection,
                                                        string perEnvConfigSection,
                                                        string dataSourceConfigSection
                                                      )
    {
        var allMsConfigurationRows = ParseMicroserviceConfiguration(msConfigSection);
        var allEnvConfigs = ParseEnvironmentConfiguration(envConfigSection);
        var perEnvironmentConfig = ParsePerEnvironmentContainerConfigurations(perEnvConfigSection);
        var containersToDataSources = ParseDataSourceConfiguration(dataSourceConfigSection);

        var validEnvironments = ValidEnvironments;

        foreach (var msConfigRow in allMsConfigurationRows)
        {
            var environmentsForMs = ToEnvironments(msConfigRow.Environments);

            foreach (var env in environmentsForMs)
            {
                var currentEnvConfig = allEnvConfigs.FirstOrDefault(x => x.Environment == env);

                if (currentEnvConfig != null)
                {
                    var containerName = msConfigRow.ContainerName;

                    var msConfigInfo = new MicroserviceConfigurationInfo()
                    {
                        Environment = env,
                        ApiProject = msConfigRow.ApiProject,
                        ContainerName = msConfigRow.ContainerName,
                        Port = msConfigRow.Port
                    };

                    if (containersToDataSources.ContainsKey(containerName))
                    {
                        msConfigInfo.DataSources = containersToDataSources[containerName].ToArray();
                    }

                    currentEnvConfig.MicroservicesConfiguration.Add(msConfigInfo);
                }
            }
        }

        var result = new ConfigurationInfo()
        {
            MicroservicesConfigurationRows = allMsConfigurationRows.ToArray(),
            EnvironmentsConfiguration = allEnvConfigs.ToArray()
        };

        BindPerEnvironmentConfigs(perEnvironmentConfig, result);

        return result;
    }
}
#>

