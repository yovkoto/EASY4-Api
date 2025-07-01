using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

<#+
public class DockerComposeYAMLRunner : TemplateRunnerBase
{

    public override string TemplateSubDirectory { get; } = "Docker";

    public DockerComposeYAMLRunner(EnvironmentConfigurationInfo environmentConfig)
        : base(environmentConfig)
    { }

    public override void Run()
    {
        var configs = base.EnvironmentConfiguration.MicroservicesConfiguration;
        var configsCount = configs.Count;

        var perMicroserviceTemplateFileName = base.TemplateFile(base.EnvironmentConfiguration.DockerComposeMicroserviceSectionTemplate);

        var microserviceConfigSection = new List<string>();

        for (var i = 0; i < configsCount; i++)
        {
            var cfg = configs[i];

            if (!cfg.MustApplyConfiguration(ConfigurationTypes.Docker))
            {
                continue;
            }

            var processor = new TemplateProcessor(perMicroserviceTemplateFileName, cfg);

            var renderedConfigSection = processor.Apply().ToList();

            if (cfg.DataSources != null && cfg.DataSources.Any())
            {
                var hasBlobStorage = cfg
                                        .DataSources
                                        .Any(x => x == Internals.BlobStorageDataSourceName);

                if (hasBlobStorage)
                {
                    renderedConfigSection.Add(Internals.BlobStorageDockerComposeLines);
                }

                var dbContexts = cfg
                                    .DataSources
                                    .Where(x => x != Internals.BlobStorageDataSourceName)
                                    .ToList();

                foreach (var dbContext in dbContexts)
                {
                    var line = $"      - ConnectionStrings__{dbContext}=${{ConnectionStrings__{dbContext}}}";
                    renderedConfigSection.Add(line);
                }
            }

            microserviceConfigSection.AddRange(renderedConfigSection);
        }

        var masterTemplateProcessor = new TemplateProcessor(
                                                                Internals.TemplateFile
                                                                    (base.EnvironmentConfiguration.DockerComposeTemplate),
                                                                microserviceConfigurationInfo: null,
                                                                microserviceConfigSection
                                                           );
        masterTemplateProcessor.ApplyAndSaveTo(base.EnvironmentConfiguration.DockerComposeDestination);

    }
}
#>