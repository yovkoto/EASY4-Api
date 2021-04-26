namespace Light.Easy.Domain.Shared.Context
{
    using Light.Easy.Domain.Shared.Configuration;
    using Light.Easy.Domain.Shared.Error;
    using Serilog;
    using System.Collections.Generic;

    public class ContainerContext
    {
        public Serilog.ILogger Logger { get; set; }

        public EasyConfiguration Configuration { get; private set; }

        public static ContainerContext Current { get; set; }

        public List<EasyException> errors { get; private set; }

        public void AddError(EasyException error) =>
            (this.errors ?? (this.errors = new List<EasyException>())).Add(error);

        public void ResetErrors() => this.errors = new List<EasyException>();

        public ContainerContext(EasyConfiguration config)
        {
            this.Configuration = config;
        }
    }
}
