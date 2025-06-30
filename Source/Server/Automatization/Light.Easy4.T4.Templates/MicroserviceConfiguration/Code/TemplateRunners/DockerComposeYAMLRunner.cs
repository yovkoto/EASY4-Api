using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

<#+
public class DockerComposeYAMLRunner : TemplateRunnerBase
{

    public DockerComposeYAMLRunner(EnvironmentConfigurationInfo environmentConfig)
        : base(environmentConfig)
    { }

    public override void Run()
    {
        var configs = base.EnvironmentConfiguration.MicroservicesConfiguration;
        var configsCount = configs.Count;

        var dockerComposeDestination = base.EnvironmentConfiguration.DockerComposeDestination;

        /*
    public string DockerComposeMicroserviceSectionTemplate => $"docker-compose-[container].{this.Environment}.yml";
    public string DockerComposeTemplate => $"docker-compose.{this.Environment}.yml";
    public string DockerComposeDestination { get; set; }
         */

        var perMicroserviceTemplateFileName = Internals.TemplateFile(base.EnvironmentConfiguration.DockerComposeMicroserviceSectionTemplate);

        var microserviceConfigSection = new List<string>();

        for (var i = 0; i < configsCount; i++)
        {
            var cfg = configs[i];

            var processor = new TemplateProcessor(perMicroserviceTemplateFileName, cfg);

            var processorResult = processor.Apply();

            microserviceConfigSection.AddRange(processorResult);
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