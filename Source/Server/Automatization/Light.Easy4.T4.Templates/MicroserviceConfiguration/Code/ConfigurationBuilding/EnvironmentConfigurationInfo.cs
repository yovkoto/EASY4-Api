using System.Collections.Generic;

<#+    
public class EnvironmentConfigurationInfo
{
    public Environments Environment { get; set; }
    public string DeploymentYamlTemplate => $"Templates/easy4-[container name]-deployment.{this.Environment}.yaml";
    public string DeploymentYamlDestination { get; set; }
    public List<MicroserviceConfigurationInfo> MicroservicesConfiguration { get; set; }
        = new List<MicroserviceConfigurationInfo>();
}
#>

