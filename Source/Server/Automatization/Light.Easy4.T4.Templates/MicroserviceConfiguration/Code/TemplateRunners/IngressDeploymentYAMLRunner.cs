using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

<#+
public class IngressDeploymentYAMLRunner : TemplateRunnerBase
{
    public override string TemplateSubDirectory { get; } = "Ingress";

    public IngressDeploymentYAMLRunner(EnvironmentConfigurationInfo environmentConfig)
        : base(environmentConfig)
    { }

    public override void Run()
    {
        var configs = base.EnvironmentConfiguration.MicroservicesConfiguration;
        var configsCount = configs.Count;

        var perMicroserviceTemplateFileName = base.TemplateFile(base.EnvironmentConfiguration.IngressDeploymentMicroserviceSectionTemplate);

        var microserviceConfigSection = new List<string>();
        var hosts = new Dictionary<string, MicroserviceConfigurationInfo>();

        var uniqueHosts = configs.SelectMany(x => x.IngressSettings.Hosts).Distinct();

        for (var i = 0; i < configsCount; i++)
        {
            var cfg = configs[i];

            if (!cfg.MustApplyConfiguration(ConfigurationTypes.Ingress))
            {
                continue;
            }


            var processor = new TemplateProcessor(perMicroserviceTemplateFileName, cfg);

            var renderedConfigSection = processor.Apply();

            microserviceConfigSection.AddRange(renderedConfigSection);
        }

        var masterTemplateProcessor = new TemplateProcessor(
                                                                base.TemplateFile
                                                                    (base.EnvironmentConfiguration.IngressDeploymentTemplate),
                                                                microserviceConfigurationInfo: null,
                                                                microserviceConfigSection
                                                           );
        masterTemplateProcessor.ApplyAndSaveTo(base.EnvironmentConfiguration.IngressDeploymentDestination);

    }
}
#>