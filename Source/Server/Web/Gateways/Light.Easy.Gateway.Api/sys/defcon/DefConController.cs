namespace Light.Easy.Gateway.Api.sys.defcon
{
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Gateway.Api.Hubs;
    using Light.Easy.Gateway.Api.sys.defcon.Models;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.SignalR;
    using System.IO;
    using System.Text;
    using System.Text.Json;
    using System.Threading.Tasks;
    using static Light.Easy.Core.Storage.Azure.Domain.Constants;

    [Route("[controller]/[action]")]
    public class DefConController : EasyBaseController
    {
        private const string DefConFileName = "defcon.json";
        private readonly IBus bus;
        private readonly IHubContext<DefConHub, IDefConHub> hubContext;

        public DefConController(IBus bus, IHubContext<DefConHub, IDefConHub> hubContext)
        {
            this.bus = bus;
            this.hubContext = hubContext;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return await EasyWrapper<DefCon>.RunAutoAsync<DefCon, object>(async () =>
            {
                var client = this.bus.CreateRequestClient<IBlobFileDownloadRequest>();

                using var request = client.Create(new
                {
                    ContainerName = BlobContainerNames.StaticFiles,
                    BlobName = DefConFileName,
                });

                var response = await request.GetResponse<IBlobFileDownloadResponse>();

                using var stream = new MemoryStream(await response.Message.Data.Value);

                var defCon = await JsonSerializer.DeserializeAsync<DefCon>(stream, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                });

                return defCon;
            }, null, null);
        }

        [HttpPut]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> Edit(DefCon model)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(async () =>
            {
                var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();

                var defConAsString = JsonSerializer.Serialize(model, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                using var request = client.Create(new
                {
                    ContainerName = BlobContainerNames.StaticFiles,
                    BlobName = DefConFileName,
                    Data = Encoding.UTF8.GetBytes(defConAsString),
                    ContentType = Constants.HttpContentType.ApplicationJson,
                });

                var response = await request.GetResponse<IBlobFileUploadResponse<string>>();

                await this.hubContext.Clients.All.DefConEdited();
                return new VoidResponseDTO();
            }, null, null);
        }
    }
}
