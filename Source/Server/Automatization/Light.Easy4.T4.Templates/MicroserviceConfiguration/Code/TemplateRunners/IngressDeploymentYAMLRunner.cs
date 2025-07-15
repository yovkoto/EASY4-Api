using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

<#+
public class IngressDeploymentYAMLRunner : TemplateRunnerBase
{
    private Dictionary<string, List<MicroserviceConfigurationInfo>> hosts
        = new Dictionary<string, List<MicroserviceConfigurationInfo>>();

    public override string TemplateSubDirectory { get; } = "Ingress";

    public IngressDeploymentYAMLRunner(EnvironmentConfigurationInfo environmentConfig)
        : base(environmentConfig)
    { }

    private void EnsureHost(string host)
    {
        if (!hosts.ContainsKey(host))
        {
            hosts.Add(host, new List<MicroserviceConfigurationInfo>());
        }
    }

    public override void Run()
    {
        var envConfig = base.EnvironmentConfiguration;

        if (!envConfig.HandleIngressDeployment)
        {
            return;
        }

        var allMicroservicesConfigs = envConfig.MicroservicesConfiguration;

        var perMicroserviceTemplateFileName = base.TemplateFile(Internals.IngressDeploymentMicroserviceSectionTemplate);

        var uniqueHosts = allMicroservicesConfigs.SelectMany(x => x.IngressSettings.Hosts).Distinct();


        var httpCors = new List<string>();
        var httpsCors = new List<string>();

        foreach (var config in allMicroservicesConfigs)
        {
            if (!config.MustApplyConfiguration(ConfigurationTypes.Ingress))
            {
                continue;
            }

            var configIngressSettings = config.IngressSettings;

            if (configIngressSettings.AddLocalhostToCORS)
            {
                httpCors.Add($"http://localhost:{config.Port}");
                httpsCors.Add($"https://localhost:{config.Port}");
            }

            var microserviceHosts = configIngressSettings.Hosts;

            const string containerHasOwnHostMarker = "Per container:";
            var containerOwnHostConfig = microserviceHosts.SingleOrDefault(x => x.StartsWith(containerHasOwnHostMarker));
            if (containerOwnHostConfig != null)
            {
                var ownHost = containerOwnHostConfig.Split([':'], StringSplitOptions.RemoveEmptyEntries)[1];

                //This is a prime candidate for refactoring -> once the TemplateProcessor is being refactored, it
                //should be handled by the resulting code.
                ownHost = ownHost.Replace("[[[CONTAINER NAME]]]", config.ContainerName);
                configIngressSettings.Hosts[0] = ownHost;

                EnsureHost(ownHost);
                hosts[ownHost].Add(config);
            }
            else
            {
                foreach (var host in microserviceHosts)
                {
                    EnsureHost(host);
                    hosts[host].Add(config);
                }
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
                var hostIndex = Array.IndexOf(cfg.IngressSettings.Hosts, host);
                var hostPaths = cfg.IngressSettings.Paths[hostIndex];
                var hostPathsCount = hostPaths.Length;

                foreach (var path in hostPaths)
                {
                    var processor = new TemplateProcessor(perMicroserviceTemplateFileName, cfg);

                    processor.ApplyValues(
                                            new Dictionary<string, string>() {
                                                                                { "INGRESS PATH", path }
                                                                             }
                                          );

                    var renderedMicroserviceConfig = processor.Apply();

                    hostConfigSection.AddRange(renderedMicroserviceConfig);
                }
            }

            var hostSectionProcessor = new TemplateProcessor(
                                                                base.TemplateFile
                                                                    (Internals.IngressDeploymentHostSectionTemplate),
                                                                microserviceConfigurationInfo: null,
                                                                hostConfigSection
                                                            );

            var renderedHostSectionConfig = hostSectionProcessor.Apply();
            hostSectionProcessor.ApplyValues(new Dictionary<string, string>() { { "INGRESS HOST URL", host } });

            hostedServicesSections.AddRange(renderedHostSectionConfig);
        }



        var masterTemplateProcessor = new TemplateProcessor(
                                                                base.TemplateFile
                                                                    (Internals.IngressDeploymentTemplate),
                                                                microserviceConfigurationInfo: null,
                                                                hostedServicesSections
                                                           );


        masterTemplateProcessor.ApplyValues(new Dictionary<string, string>()
        {
            { "HTTP:LOCALHOST:PORT", string.Join(",", httpCors) },
            { "HTTPS:LOCALHOST:PORT", string.Join(",", httpsCors) }
        });

        masterTemplateProcessor.ApplyAndSaveTo(envConfig.IngressDeploymentDestination);

    }
}
#>