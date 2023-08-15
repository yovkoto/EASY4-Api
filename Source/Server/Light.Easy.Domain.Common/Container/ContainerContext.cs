namespace Light.Easy.Domain.Common.Context
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Serilog;
    using static Light.Easy.Domain.Common.Constants;

    public class ContainerContext
    {
        [Obsolete("Use the other ctor", true)]
        public ContainerContext()
        {
            // fix for An error occurred while trying to create a DataContractSerializer for the type '"Light.Easy.Domain.Common.Context.ContainerContext"
        }

        public ILogger Logger { get; set; }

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

        public EasyContainer GetContainer(string key)
        {
            var cont = this.Configuration.Global.Containers.Where(x => x.Key == key).FirstOrDefault();

            if (cont == null)
            {
                throw new EasyException(ErrorCodes.Internal.ContainerApiNotConfigured, $"Missing: {key}");
            }

            return cont;
        }

        public void LogJournal(object data)
        {
            var log = this.Configuration.Global.Containers.Where(x => x.Key == Containers.Log).FirstOrDefault();

            if (log != null)
            {
                NetHelper.Run(new NetRequest()
                {
                    Url = NetPath.Combine(log.Url, "log/journal"),
                    Method = System.Net.Http.HttpMethod.Post,
                    Data = data
                });
            }
        }
    }
}
