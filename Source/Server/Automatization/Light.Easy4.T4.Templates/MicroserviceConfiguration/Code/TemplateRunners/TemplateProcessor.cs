using System.Collections.Generic;
using System.Text;

<#+
public class TemplateProcessor
{
    private readonly string templateFile;
    private readonly MicroserviceConfigurationInfo microserviceConfigurationInfo;

    public TemplateProcessor(string templateFile, MicroserviceConfigurationInfo microserviceConfigurationInfo)
    {
        this.templateFile = Path.Combine(Internals.BasePath, templateFile);
        this.microserviceConfigurationInfo = microserviceConfigurationInfo;
    }

    private string ApplyValues(string originalLine, Dictionary<string, string> values)
    {
        var sb = new StringBuilder(originalLine);

        foreach (var pair in values)
        {
            sb.Replace($"[[[{pair.Key}]]]", pair.Value);
        }

        return sb.ToString();
    }

    public string[] Apply()
    {
        var result = File.ReadAllLines(this.templateFile);
        var linesCount = result.Length;
        var info = this.microserviceConfigurationInfo;

        var readinessSettings = info.ReadinessProbeSettings;

        var replacements = new Dictionary<string, string>()
        {
            
            { "PORT", info.Port.ToString() },
            { "DATA MOUNT PATH", info.DataMountPath },
            { "MEMORY MI", info.MemoryMi.ToString() },
            { "READINESS FAILURE THRESHOLD", readinessSettings.FailureThreshold.ToString() },
            { "READINESS TIMEOUT SECONDS" , readinessSettings.TimeoutSeconds.ToString() },


            { "CONTAINER NAME", info.ContainerName }, //This comes last so a replacement of a placeholder with another with a value is possible.
        };

        for (var i = 0; i < linesCount; i++)
        {
            var original = result[i];

            result[i] = ApplyValues(original, replacements);
        }

        return result;
    }

    public void ApplyAndSaveTo(string outputFile)
    {
        var applied = this.Apply();

        File.WriteAllLines(outputFile, applied);
    }
}
#>
