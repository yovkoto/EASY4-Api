namespace Light.Easy.Domain.Common.Configuration
{
    /// <summary>
    /// this class will be used for tools configuration in the appsettings.
    /// </summary>
    public class ConfigTool
    {
        public string Id { get; set; }

        public bool Active { get; set; }

        public string Dsn { get; set; }
    }
}
