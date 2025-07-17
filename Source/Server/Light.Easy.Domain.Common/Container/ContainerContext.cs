namespace Light.Easy.Domain.Common.Context
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.Extensions.Hosting;
    using static Light.Easy.Domain.Common.Constants;
    using ILogger = Serilog.ILogger;

    public class ContainerContext
    {
        public ILogger Logger { get; set; }

        public EasyConfiguration Configuration { get; private set; }

        public static ContainerContext Current { get; set; }

        public IHostEnvironment Environment { get; set; }

        public bool IsStagingEnvironment => this.Environment.IsStaging();

        /// <summary>
        /// Deliversz all available endpoints part of the current container.
        /// </summary>
        private IEnumerable<MessageEndpoint> Endpoints => this.Configuration.Messaging.Endpoints.Where(x => x.Container == this.Configuration.AppKey).ToList();


        [Obsolete("Use the other ctor", true)]
        public ContainerContext()
        {
            // fix for An error occurred while trying to create a DataContractSerializer for the type '"Light.Easy.Domain.Common.Context.ContainerContext"
        }

        public ContainerContext(EasyConfiguration config)
        {
            this.Configuration = config;
        }

        public ContainerContext(EasyConfiguration config, IHostEnvironment environment)
            : this(config)
        {
            this.Environment = environment;
        }

        public MessageEndpoint FindEndpoint(string id)
        {
            if (this.Configuration.Messaging != null && this.Configuration.Messaging.Endpoints != null)
            {
                return this.Endpoints.Where(x => x.Id == id).FirstOrDefault();
            }

            return null;
        }

        /// <summary>
        /// Will return the url of the current container. If not configured then null.
        /// </summary>
        public string Url
        {
            get
            {
                var c = this.GetContainer(this.Configuration.AppKey);

                return c != null ? c.Url : null;
            }
        }

        public List<EasyException> Errors { get; private set; }

        public void AddError(EasyException error) =>
            (this.Errors ??= new List<EasyException>()).Add(error);

        public void ResetErrors() => this.Errors = new List<EasyException>();

        public EasyContainer GetContainer(string key)
        {
            var cont = this.Configuration.Global.Containers.Where(x => x.Key == key).FirstOrDefault()
                ?? throw new EasyException(ErrorCodes.Internal.ContainerApiNotConfigured, $"Missing: {key}");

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
