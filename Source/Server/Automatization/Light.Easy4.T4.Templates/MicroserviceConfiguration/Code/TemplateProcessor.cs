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

    public string[] Apply()
    {
        var result = File.ReadAllLines(this.templateFile);
        var linesCount = result.Length;
        var portStr = this.microserviceConfigurationInfo.Port.ToString();

        for (var i = 0; i < linesCount; i++)
        {
            var original = result[i];

            result[i] = original
                                .Replace("[[[CONTAINER NAME]]]", this.microserviceConfigurationInfo.ContainerName)
                                .Replace("[[[PORT]]]", portStr);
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
