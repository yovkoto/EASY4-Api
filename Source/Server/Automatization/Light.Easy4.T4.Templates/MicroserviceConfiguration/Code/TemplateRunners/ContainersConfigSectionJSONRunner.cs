using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

<#+
public class ContainersConfigSectionJSONRunner : TemplateRunnerBase
{

    public override string TemplateSubDirectory { get; } = "ContainersConfigSection";

    public ContainersConfigSectionJSONRunner(EnvironmentConfigurationInfo environmentConfig)
        : base(environmentConfig)
    { }

    public override void Run()
    {
        var envConfig = base.EnvironmentConfiguration;

        if (!envConfig.HandleContainers)
        {
            return;
        }

        var configs = envConfig.MicroservicesConfiguration;
        var configsCount = configs.Count;

        var perMicroserviceTemplateFileName = base.TemplateFile(Internals.ContainersMicroserviceTemplate);

        var microserviceConfigSection = new List<string>();

        for (var i = 0; i < configsCount; i++)
        {
            var cfg = configs[i];

            if (!cfg.MustApplyConfiguration(ConfigurationTypes.Containers))
            {
                continue;
            }

            var processor = new TemplateProcessor(perMicroserviceTemplateFileName, cfg);

            var renderedConfigSection = processor.Apply();

            renderedConfigSection[renderedConfigSection.Length - 1] += ',';
            microserviceConfigSection.AddRange(renderedConfigSection);
        }

        var lastRowIndex = microserviceConfigSection.Count - 1;

        var lastRow = microserviceConfigSection[lastRowIndex];
        lastRow = lastRow.Replace(",", "");
        microserviceConfigSection[lastRowIndex] = lastRow;

        var masterTemplateProcessor = new TemplateProcessor(
                                                                base.TemplateFile
                                                                    (Internals.ContainersTemplate),
                                                                microserviceConfigurationInfo: null,
                                                                microserviceConfigSection
                                                           );
        masterTemplateProcessor.ApplyAndSaveTo(envConfig.ContainersDestination);

    }
}
#>