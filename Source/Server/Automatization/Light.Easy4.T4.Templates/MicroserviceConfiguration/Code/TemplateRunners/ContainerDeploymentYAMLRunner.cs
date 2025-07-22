using System.IO;
using System.Runtime.CompilerServices;

<#+
public class ContainerDeploymentYAMLRunner : TemplateRunnerBase
{

    public ContainerDeploymentYAMLRunner(EnvironmentConfigurationInfo environmentConfig)
        : base(environmentConfig)
    { }

    private string YamlFileName(string containerName)
        => $"easy4-{containerName}-deployment.yaml";

    private string Yaml(string containerName)
        => Path.Combine(base.EnvironmentConfiguration.DeploymentYamlDestination, YamlFileName(containerName));

    public override string TemplateSubDirectory { get; } = "Deployment";

    public override void Run()
    {
        var envConfig = base.EnvironmentConfiguration;

        if (!envConfig.HandleDeploymentYaml)
        {
            return;
        }

        var configs = envConfig.MicroservicesConfiguration;
        var configsCount = configs.Count;
        var tasks = new Task[configsCount];

        var deploymentDestination = envConfig.DeploymentYamlDestination;

        //Delete all relevant files; That way, no longer needed yamls will be purged.
        var existingYamls = Directory.GetFiles(envConfig.DeploymentYamlDestination, YamlFileName("*"));

        foreach (var existing in existingYamls)
        {
            File.Delete(existing);
        }

        for (var i = 0; i < configsCount; i++)
        {
            var configIndex = i;

            var task = Task.Run(() =>
            {
                var cfg = configs[configIndex];

                if (cfg.MustApplyConfiguration(ConfigurationTypes.Deployment))
                {
                    var generalDeploymentYamlTemplate = base.TemplateFile(Internals.DeploymentYamlTemplate);

                    var customDeploymentTemplateName = generalDeploymentYamlTemplate.Replace("[container]", cfg.ContainerName);

                    var processedDeploymentTemplate =
                                                        File.Exists(customDeploymentTemplateName)
                                                        ? customDeploymentTemplateName
                                                        : generalDeploymentYamlTemplate;

                    var processor = new TemplateProcessor(processedDeploymentTemplate, cfg);

                    processor.ApplyAndSaveTo(Yaml(cfg.ContainerName));
                }
            });

            tasks[i] = task;
        }

        Task.WhenAll(tasks);
    }
}
#>