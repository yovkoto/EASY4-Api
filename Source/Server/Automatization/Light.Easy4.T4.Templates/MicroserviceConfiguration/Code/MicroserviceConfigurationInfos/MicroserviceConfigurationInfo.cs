using System.Linq;

<#+
public class MicroserviceConfigurationInfo
{
    public ConfigurationTypes[] ApplicableConfigurationTypes { get; set; }
    public bool MustApplyConfiguration(ConfigurationTypes configType) 
        => ApplicableConfigurationTypes.Any(x => x == ConfigurationTypes.ALL || x == configType);

    public EasyEnvironments Environment { get; set; }
    public string ContainerName { get; set; }
    public int? Port { get; set; }
    public string ApiProject { get; set; }

    public string[] DataSources { get; set; }

    public int Replicas { get; set; }
    public int MemoryMi { get; set; }
    public string DataMountPath { get; set; }

    public string ContainerURL { get; set; }
    public IngressSettings IngressSettings { get; set; } = new IngressSettings();
    public ReadinessProbeSettings ReadinessProbeSettings { get; set; } = new ReadinessProbeSettings();
}
#>
