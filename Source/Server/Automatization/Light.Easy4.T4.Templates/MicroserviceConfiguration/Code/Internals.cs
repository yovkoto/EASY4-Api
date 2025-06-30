using System.IO;

<#+
public static class Internals
{
    public const string BasePath = @"Automatization/Light.Easy4.T4.Templates/MicroserviceConfiguration";
    public static readonly string TemplatesPath = Path.Combine(BasePath, "Templates");
    public static string TemplateFile(string templateFileName) => Path.Combine(TemplatesPath, templateFileName);
}
#>
