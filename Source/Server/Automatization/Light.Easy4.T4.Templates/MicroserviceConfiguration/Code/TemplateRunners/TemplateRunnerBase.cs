using System.IO;

<#+
public abstract class TemplateRunnerBase
{
    public EnvironmentConfigurationInfo EnvironmentConfiguration { get; }
    public abstract string TemplateSubDirectory { get; }

    public TemplateRunnerBase(EnvironmentConfigurationInfo environmentConfig)
    {
        this.EnvironmentConfiguration = environmentConfig;
    }

    protected string TemplateFile(string fileName)
        => Path.Combine(this.TemplateSubDirectory, Internals.TemplateFile(fileName));

    public abstract void Run();
}
#>
