<#+
public class MicroserviceConfigurationInfo
{
    public Environments Environment { get; set; }
    public string ContainerName { get; set; }
    public int Port { get; set; }
    public string ApiProject { get; set; }

    public string[] DataSources { get; set; }

    public string DataMountPath { get; set; }
    public int MemoryMi { get; set; }
    public ReadinessProbeSettings ReadinessProbeSettings { get; set; } = new ReadinessProbeSettings();
}
#>
