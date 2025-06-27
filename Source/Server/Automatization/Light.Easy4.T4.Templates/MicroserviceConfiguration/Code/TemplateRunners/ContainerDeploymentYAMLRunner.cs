using System.IO;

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

    public override void Run()
    {
        var configs = base.EnvironmentConfiguration.MicroservicesConfiguration;
        var configsCount = configs.Length;
        var tasks = new Task[configsCount];

        var deploymentDestination = base.EnvironmentConfiguration.DeploymentYamlDestination;

        //Delete all relevant files; That way, no longer needed yamls will be purged.
        var existingYamls = Directory.GetFiles(base.EnvironmentConfiguration.DeploymentYamlDestination, YamlFileName("*"));

        foreach(var existing in existingYamls)
        {
            File.Delete(existing);
        }

        for (var i = 0; i < configsCount; i++)
        {
            var configIndex = i;

            var task = Task.Run(() =>
            {
                var cfg = configs[configIndex];

                var processor = new TemplateProcessor(base.EnvironmentConfiguration.DeploymentYamlTemplate, cfg);

                processor.ApplyAndSaveTo(Yaml(cfg.ContainerName));
            });

            tasks[i] = task;
        }

        Task.WhenAll(tasks);
    }
}
#>