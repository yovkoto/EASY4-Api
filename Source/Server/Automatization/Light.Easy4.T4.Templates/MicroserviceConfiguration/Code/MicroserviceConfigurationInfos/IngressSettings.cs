<#+
public class IngressSettings
{
    public string ServiceName { get; set; }
    public string PortType { get; set; }
    public string[][] Paths { get; set; }
    public string PathType { get; set; }
    public string[] Hosts { get; set; }
    public bool AddLocalhostToCORS { get; set; }
}
#>
