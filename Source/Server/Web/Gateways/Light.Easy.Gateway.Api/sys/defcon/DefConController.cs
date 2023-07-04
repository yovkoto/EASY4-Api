namespace Light.Easy.Gateway.Api.sys.defcon
{
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Gateway.Api.sys.defcon.Models;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using System.Text;
    using System.Text.Json;
    using System.Threading.Tasks;
    using static Light.Easy.Core.Storage.Azure.Domain.Constants;

    [Route("[controller]/[action]")]
    public class DefConController : EasyBaseController
    {
        private const string DefConFileName = "defcon.json";
        private readonly IBus bus;

        public DefConController(IBus bus)
        {
            this.bus = bus;
        }

        [HttpPut]
        public async Task<IActionResult> Edit(DefCon model)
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

            return Ok();
        }
    }
}
