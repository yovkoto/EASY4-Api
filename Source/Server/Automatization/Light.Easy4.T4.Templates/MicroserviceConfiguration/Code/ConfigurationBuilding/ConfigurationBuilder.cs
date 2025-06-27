using System;
using System.Collections.Generic;
using System.Linq;

<#+
public static class ConfigurationBuilder
{
    private static Environments[] ValidEnvironments
        =  //T4 engine doesn't pick up the Generic form of GetValues() for some reason.
        ((Environments[])Enum.GetValues(typeof(Environments))).Where(x => x != Environments.ALL).ToArray();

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
                .Split([','], StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToArray();

    private static string[] SplitToColumnValues(string rawLine)
    {
        return rawLine.Split(['\t'], StringSplitOptions.RemoveEmptyEntries);
    }

    private static Environments[] ExtractEnvironmentsFromString(string rawValue)
    {
        var result = rawValue
                               .Trim()
                               .Split([','], StringSplitOptions.RemoveEmptyEntries)
                               .Select(x => (Environments)Enum.Parse(typeof(Environments), x.Trim(), ignoreCase: true))
                               .ToArray();

        if (result.Any(x => x == Environments.ALL))
        {
            return [Environments.ALL];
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

            var config = new MicroserviceConfigurationRow()
            {
                Project = properties[0],
                ContainerName = properties[1],
                Port = int.Parse(properties[2]),
                Environments = ExtractEnvironmentsFromString(properties[3])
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
                Environment = (Environments)Enum.Parse(typeof(Environments), properties[0], ignoreCase: true),
                DeploymentYamlDestination = properties[1]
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

            var parsedRow = new PerEnvironmentConfigurationRow()
            {
                RowTitle = rowTitle,
                Environments = ExtractEnvironmentsFromString(columnValues[1]),
                DefaultValue = columnValues[2].Trim(),
                CustomValues = columnValues[3]
                                                .Split([','], StringSplitOptions.RemoveEmptyEntries)
                                                .Select(x => x.Trim())
                                                .ToArray()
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
            var environments = row.Environments;
            var defaultValue = row.DefaultValue;
            var customValues = row.CustomValues;


        }
    }

    public static ConfigurationInfo BuildConfiguration(
                                                        string msConfigSection,
                                                        string envConfigSection,
                                                        string perEnvConfigSection
                                                      )
    {
        var allMsConfigurationRows = ParseMicroserviceConfiguration(msConfigSection);
        var allEnvConfigs = ParseEnvironmentConfiguration(envConfigSection);
        var perEnvironmentConfig = ParsePerEnvironmentContainerConfigurations(perEnvConfigSection);

        var validEnvironments = ValidEnvironments;

        foreach (var msConfigRow in allMsConfigurationRows)
        {
            var environmentsForMs = msConfigRow.Environments.Any(x => x == Environments.ALL)
                ? validEnvironments
                : msConfigRow.Environments;

            foreach (var env in environmentsForMs)
            {
                var currentEnvConfig = allEnvConfigs.FirstOrDefault(x => x.Environment == env);

                if (currentEnvConfig != null)
                {
                    var msConfigInfo = new MicroserviceConfigurationInfo()
                    {
                        Environment = env,
                        Project = msConfigRow.Project,
                        ContainerName = msConfigRow.ContainerName,
                        Port = msConfigRow.Port
                    };

                    currentEnvConfig.MicroservicesConfiguration.Add(msConfigInfo);
                }
            }
        }

        //foreach (var env in validEnvironments)
        //{
        //    var currentEnvMicroservicesRows = allMsConfigurationRows.Where(x => x.Environments.Contains(Environments.ALL) || x.Environments.Contains(env)).ToList();

        //    var currentEnvConfig = allEnvConfigs.Where(x => x.Environment == env).FirstOrDefault();

        //    if (currentEnvConfig != null)
        //    {
        //        foreach(var msRow in currentEnvMicroservicesRows)
        //        {

        //        }

        //        currentEnvConfig.MicroservicesConfiguration = currentEnvMicroservicesRows.ToArray();
        //    }
        //}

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

