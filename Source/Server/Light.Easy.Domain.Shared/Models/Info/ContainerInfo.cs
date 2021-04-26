namespace Light.Easy.Domain.Shared.Models.Info
{
    using Light.Easy.Domain.Shared.Context;
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Text;

    public class ContainerInfo
    {
        public string Name { get; set; }

        public string Version { get; set; }

        public string Gateway { get; set; }

        public static ContainerInfo Get() {
            var asm = Assembly.GetEntryAssembly().GetName();
            return new ContainerInfo() { 
                Name = ContainerContext.Current.Configuration.AppKey,
                Version = $"{asm.Version.Major}.{asm.Version.Minor}.{asm.Version.Build}",
                Gateway = ContainerContext.Current.Configuration.Gateway.Url
            };
        }
    }
}
