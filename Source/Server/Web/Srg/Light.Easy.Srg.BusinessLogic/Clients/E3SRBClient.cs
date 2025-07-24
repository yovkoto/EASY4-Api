namespace Light.Easy.Srg.BusinessLogic.Clients
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Light.Easy.Srg.BusinessLogic.Abstractions;
    using Light.Easy.Srg.Domain.Classes.DTO.External.Outgoing;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class E3SRBClient : BaseClient, IE3SRBClient
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly ILogger logger;

        private string AuthToken => EasyPrincipal.GetTokenValueFromContextAccessor(this.httpContextAccessor);

        public E3SRBClient(IHttpContextAccessor httpContextAccessor, ILogger<E3SRBClient> logger)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.logger = logger;
        }

        public async Task Relay(SRBSignalRMessage message)
        {
            try
            {
                var container = ContainerContext.Current.Configuration.GetContainer(Constants.Containers.Easy3Local);
                var url = NetPath.Combine(container.Url, "srb/srb");

                this.logger.LogInformation($"Will relay to E3 {url} : \r\n {JsonConvert.SerializeObject(message)}");

                await Task.Run(() =>
                {
                    var res = NetHelper.Run(new NetRequest()
                    {
                        Url = url,
                        Method = System.Net.Http.HttpMethod.Post,
                        Data = message,
                        Headers = new Dictionary<string, string>()
                    {
                        { Constants.Security.Authorization, this.AuthToken }
                    }
                    });
                });
            }
            catch (Exception e)
            {
                this.logger.LogError(e, "Exception in E3 SRB Client");
                this.logger.LogError(JsonConvert.SerializeObject(message));
            }
        }
    }
}
