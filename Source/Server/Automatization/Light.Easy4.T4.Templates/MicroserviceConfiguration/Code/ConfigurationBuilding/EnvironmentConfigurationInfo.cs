using System.Collections.Generic;

<#+    
public class EnvironmentConfigurationInfo
{
    public EasyEnvironments Environment { get; set; }

    //deployment.yml
    public string DeploymentYamlDestination { get; set; }
    public bool HandleDeploymentYaml => DeploymentYamlDestination != Internals.SkipEnvironmentTemplateNameValue;

    //docker-compose.yml
    public string DockerComposeDestination { get; set; }
    public bool HandleDockerCompose => DockerComposeDestination != Internals.SkipEnvironmentTemplateNameValue;

    //ingress-deployment.yaml
    public string IngressDeploymentDestination { get; set; }
    public bool HandleIngressDeployment => IngressDeploymentDestination != Internals.SkipEnvironmentTemplateNameValue;

    //containers.json
    public string ContainersDestination { get; set; }
    public bool HandleContainers => ContainersDestination != Internals.SkipEnvironmentTemplateNameValue;

    public List<MicroserviceConfigurationInfo> MicroservicesConfiguration { get; set; }
        = new List<MicroserviceConfigurationInfo>();
}
#>

