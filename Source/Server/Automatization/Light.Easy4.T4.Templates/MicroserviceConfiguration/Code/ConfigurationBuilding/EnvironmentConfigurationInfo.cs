using System.Collections.Generic;

<#+    
public class EnvironmentConfigurationInfo
{
    public Environments Environment { get; set; }

    //deployment.yml
    public string DeploymentYamlTemplate => $"easy4-[container]-deployment.{this.Environment}.yaml.TXT";
    public string DeploymentYamlDestination { get; set; }

    //docker-compose.yml
    public string DockerComposeMicroserviceSectionTemplate => $"docker-compose-[container].{this.Environment}.yml.TXT";
    public string DockerComposeTemplate => $"docker-compose.{this.Environment}.yml.TXT";
    public string DockerComposeDestination { get; set; }

    //ingress-deployment.yaml
    public string IngressDeploymentMicroserviceSectionTemplate => $"ingress-deployment-[container].{this.Environment}.yaml.TXT";
    public string IngressDeploymentHostSectionTemplate => $"ingress-deployment- host section.{this.Environment}.yaml.TXT";
    public string IngressDeploymentTemplate => $"ingress-deployment.{this.Environment}.yaml.TXT";
    public string IngressDeploymentDestination { get; set; }

    //containers.json
    public string ContainersMicroserviceTemplate => $"containers-[container].json.TXT";    
    public string ContainersTemplate => $"containers.{this.Environment}.json.TXT";
    public string ContainersDestination { get; set; }

    public List<MicroserviceConfigurationInfo> MicroservicesConfiguration { get; set; }
        = new List<MicroserviceConfigurationInfo>();
}
#>

