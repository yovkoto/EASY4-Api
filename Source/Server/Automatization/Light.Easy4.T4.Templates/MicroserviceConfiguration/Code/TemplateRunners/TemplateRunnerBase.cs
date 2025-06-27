<#+
public abstract class TemplateRunnerBase
{
    public EnvironmentConfigurationInfo EnvironmentConfiguration { get; }

    public TemplateRunnerBase(EnvironmentConfigurationInfo environmentConfig)
    {
        this.EnvironmentConfiguration = environmentConfig;
    }

    public abstract void Run();
}
#>
