namespace Light.Easy.Domain.Shared.GlobalConfigSettings
{
    using System.Collections.Generic;

    public class SerilogSettings
    {
        public List<string> Using { get; set; }

        public MinimumLevelSettings MinimumLevel { get; set; }

        public List<WriteToSettings> WriteTo { get; set; }

        public List<string> Enrich { get; set; }
    }

    public class MinimumLevelSettings
    {
        public string Default { get; set; }

        public Dictionary<string, string> Override { get; set; }
    }

    public class WriteToSettings
    {
        public string Name { get; set; }

        public ArgsSettings Args { get; set; }
    }

    public class ArgsSettings
    {
        public List<ConfigureSettings> configure { get; set; }
    }

    public class ConfigureSettings
    {
        public string Name { get; set; }

        public Dictionary<string, string> Args { get; set; }
    }
}
