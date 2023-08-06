namespace Light.Easy.Domain.Shared.Models.Info
{
    using System.Reflection;
    using Light.Easy.Domain.Common.Context;

    public class ContainerInfo
    {
        public string Name { get; set; }

        public string Version { get; set; }

        public string Gateway { get; set; }

        // todo: should be removed in next versions
        public object Config { get; set; }

        public static ContainerInfo Get()
        {
            var asm = Assembly.GetEntryAssembly().GetName();
            return new ContainerInfo()
            {
                Name = ContainerContext.Current.Configuration.AppKey,
                Version = $"{asm.Version.Major}.{asm.Version.Minor}.{asm.Version.Build}",
                Gateway = ContainerContext.Current.Configuration.Gateway.Url,
                Config = ContainerContext.Current.Configuration
            };
        }
    }
}
