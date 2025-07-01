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
        var allMicroservicesConfigs = base.EnvironmentConfiguration.MicroservicesConfiguration;

        var perMicroserviceTemplateFileName = base.TemplateFile(base.EnvironmentConfiguration.IngressDeploymentMicroserviceSectionTemplate);

        var hosts = new Dictionary<string, List<MicroserviceConfigurationInfo>>();

        var uniqueHosts = allMicroservicesConfigs.SelectMany(x => x.IngressSettings.Hosts).Distinct();

        foreach (var config in allMicroservicesConfigs)
        {
            var microserviceHosts = config.IngressSettings.Hosts;

            foreach (var host in microserviceHosts)
            {
                if (!hosts.ContainsKey(host))
                {
                    hosts.Add(host, new List<MicroserviceConfigurationInfo>());
                }

                hosts[host].Add(config);
            }
        }

        var hostedServicesSections = new List<string>();

        foreach (var pair in hosts)
        {
            var host = pair.Key;
            var perHostMicroServicesConfigs = pair.Value;
            var configsCount = perHostMicroServicesConfigs.Count;
            var hostConfigSection = new List<string>();

            foreach (var cfg in perHostMicroServicesConfigs)
            {
                if (!cfg.MustApplyConfiguration(ConfigurationTypes.Ingress))
                {
                    continue;
                }

                foreach (var path in cfg.IngressSettings.Paths)
                {
                    var processor = new TemplateProcessor(perMicroserviceTemplateFileName, cfg);

                    processor.ApplyValues(new Dictionary<string, string>() { { "INGRESS PATH", path } });
                    var renderedMicroserviceConfig = processor.Apply();

                    hostConfigSection.AddRange(renderedMicroserviceConfig);
                }

            }

            var hostSectionProcessor = new TemplateProcessor(
                                                                base.TemplateFile
                                                                    (base.EnvironmentConfiguration.IngressDeploymentHostSectionTemplate),
                                                                microserviceConfigurationInfo: null,
                                                                hostConfigSection
                                                            );

            var renderedHostSectionConfig = hostSectionProcessor.Apply();
            hostSectionProcessor.ApplyValues(new Dictionary<string, string>() { { "INGRESS HOST URL", host } });

            hostedServicesSections.AddRange(renderedHostSectionConfig);
        }



        var masterTemplateProcessor = new TemplateProcessor(
                                                                base.TemplateFile
                                                                    (base.EnvironmentConfiguration.IngressDeploymentTemplate),
                                                                microserviceConfigurationInfo: null,
                                                                hostedServicesSections
                                                           );
        masterTemplateProcessor.ApplyAndSaveTo(base.EnvironmentConfiguration.IngressDeploymentDestination);

    }
}
#>