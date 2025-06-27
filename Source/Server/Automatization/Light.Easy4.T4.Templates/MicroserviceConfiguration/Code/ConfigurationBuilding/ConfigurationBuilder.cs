<#+
public static class ConfigurationBuilder
{
    private static string[] PreProcessConfigSection(string rawSection)
    {
        return
                rawSection
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
                .Where(x => !string.IsNullOrWhiteSpace(x) && !x.Trim().StartsWith("#"))
                .ToArray();
    }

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

    private static List<MicroserviceConfigurationInfo> ParseMicroserviceConfiguration(string rawSection)
    {
        var preProcessed = PreProcessConfigSection(rawSection);

        var result = new List<MicroserviceConfigurationInfo>();

        foreach (var line in preProcessed)
        {
            var properties = SplitToColumnValues(line);

            var config = new MicroserviceConfigurationInfo()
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

    private static List<PerEnvironmentContainerConfigurationRow> ParsePerEnvironmentContainerConfigurations(string rawSection)
    {
        var result = new List<PerEnvironmentContainerConfigurationRow>();

        var preProcessed = PreProcessConfigSection(rawSection);

        foreach (var line in preProcessed)
        {
            var columnValues = SplitToColumnValues(line);

            var parsedRow = new PerEnvironmentContainerConfigurationRow()
            {
                RowTitle = columnValues[0],
                Environments = ExtractEnvironmentsFromString(columnValues[1]),
                DefaultValue = columnValues[2],
                CustomValues = columnValues[3]
                                                .Split([','], StringSplitOptions.RemoveEmptyEntries)
                                                .Select(x => x.Trim())
                                                .ToArray()
            };
        }

        return result;
    }

    public static ConfigurationInfo BuildConfiguration(
                                                        string msConfigSection,
                                                        string envConfigSection,
                                                        string perEnvContainerConfigSection
                                                      )
    {
        var msConfig = ParseMicroserviceConfiguration(msConfigSection);
        var fullEnvConfig = ParseEnvironmentConfiguration(envConfigSection);

        //T4 engine doesn't pick up the Generic form of GetValues() for some reason.
        var environmentKeys = ((Environments[])Enum.GetValues(typeof(Environments))).Where(x => x != Environments.ALL).ToArray();

        foreach (var env in environmentKeys)
        {
            var envMicroservices = msConfig.Where(x => x.Environments.Contains(Environments.ALL) || x.Environments.Contains(env)).ToList();

            var envConfig = fullEnvConfig.Where(x => x.Environment == env).FirstOrDefault();

            if (envConfig != null)
            {
                envConfig.MicroservicesConfiguration = envMicroservices.ToArray();
            }
        }

        var result = new ConfigurationInfo()
        {
            MicroservicesConfiguration = msConfig.ToArray(),
            EnvironmentsConfiguration = fullEnvConfig.ToArray()
        };

        return result;
    }
}
#>

