<#+
public class MicroserviceConfigurationInfo
{
    public Environments Environment { get; set; }
    public string Project { get; set; }
    public string ContainerName { get; set; }
    public int Port { get; set; }
    public int MemoryMi { get; set; }
    public int FailureThreshold { get; set; }
    public int TimeoutSeconds { get; set; }
}
#>
