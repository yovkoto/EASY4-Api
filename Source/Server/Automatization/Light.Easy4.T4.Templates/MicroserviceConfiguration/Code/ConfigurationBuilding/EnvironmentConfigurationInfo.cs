using System.Collections.Generic;

<#+    
public class EnvironmentConfigurationInfo
{
    public Environments Environment { get; set; }

    //deployment.yml
    public string DeploymentYamlTemplate => $"easy4-[container]-deployment.{this.Environment}.yaml";
    public string DeploymentYamlDestination { get; set; }

    //docker-compose.yml
    public string DockerComposeMicroserviceSectionTemplate => $"docker-compose-[container].{this.Environment}.yml";
    public string DockerComposeTemplate => $"docker-compose.{this.Environment}.yml";
    public string DockerComposeDestination { get; set; }

    //ingress-deployment.yaml
    public string IngressDeploymentMicroserviceSectionTemplate => $"ingress-deployment-[container].{this.Environment}.yaml";
    public string IngressDeploymentTemplate => $"ingress-deployment.{this.Environment}.yaml";
    public string IngressDeploymentDestination { get; set; }

    public List<MicroserviceConfigurationInfo> MicroservicesConfiguration { get; set; }
        = new List<MicroserviceConfigurationInfo>();
}
#>

