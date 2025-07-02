using System.Collections.Generic;

<#+    
public class EnvironmentConfigurationInfo
{
    public Environments Environment { get; set; }

    //deployment.yml
    public string DeploymentYamlDestination { get; set; }

    //docker-compose.yml
    public string DockerComposeDestination { get; set; }

    //ingress-deployment.yaml
    public string IngressDeploymentDestination { get; set; }

    //containers.json
    public string ContainersDestination { get; set; }

    public List<MicroserviceConfigurationInfo> MicroservicesConfiguration { get; set; }
        = new List<MicroserviceConfigurationInfo>();
}
#>

