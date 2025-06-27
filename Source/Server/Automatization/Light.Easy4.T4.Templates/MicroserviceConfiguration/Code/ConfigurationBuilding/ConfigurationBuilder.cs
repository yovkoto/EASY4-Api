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

    private static string[] SplitToProperties(string rawLine)
    {
        return rawLine.Split(['\t'], StringSplitOptions.RemoveEmptyEntries);
    }

    private static List<MicroserviceConfigurationInfo> ParseMicroserviceConfiguration(string rawSection)
    {
        var preProcessed = PreProcessConfigSection(rawSection);

        var result = new List<MicroserviceConfigurationInfo>();

        foreach (var line in preProcessed)
        {
            var properties = SplitToProperties(line);

            var trimmedEnvironments = properties[3].Trim();
            var environments =
                                trimmedEnvironments
                                .Split([','], StringSplitOptions.RemoveEmptyEntries)
                                .Select(x => (Environments)Enum.Parse(typeof(Environments), x, ignoreCase: true));

            if (environments.Any(x => x == Environments.ALL))
            {
                environments = [Environments.ALL];
            }

            var config = new MicroserviceConfigurationInfo()
            {
                Project = properties[0],
                ContainerName = properties[1],
                Port = int.Parse(properties[2]),
                Environments = properties[3]
                                                .Split([','], StringSplitOptions.RemoveEmptyEntries)
                                                .Select(x => (Environments)Enum.Parse(typeof(Environments), x, ignoreCase: true))
                                                .ToArray()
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
            var properties = SplitToProperties(line);

            var config = new EnvironmentConfigurationInfo()
            {
                Environment = (Environments)Enum.Parse(typeof(Environments), properties[0], ignoreCase: true),
                DeploymentYamlDestination = properties[1]
            };

            result.Add(config);
        }

        return result;
    }

    public static ConfigurationInfo BuildConfiguration(string msConfigSection, string envConfigSection)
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

