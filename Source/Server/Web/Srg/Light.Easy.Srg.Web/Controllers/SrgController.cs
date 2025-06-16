using Light.Easy.Brand.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Light.Easy.Srg.Web.Hubs;
using Microsoft.AspNetCore.Authorization;
using Light.Easy.Domain.Common.Context;
using System.Linq;
using Light.Easy.Domain.Common;
using IO = System.IO;

namespace Light.Easy.Srg.Web.Controllers
{

    [AllowAnonymous]

    [ApiController]
    [Route("[controller]")]
    public class SrgController : Controller
    {
        const string signalRJsFileName = "scripts/signalRRoutines.js";
        const string signalRJsResponseFileName = "signalRRoutines.js";

        const string htmlFileName = "HTML/Test{0}.html";

        const string hostSpecMarker = "[HOSTSPEC]";

        private IBrandContainerService brandService;
        private readonly ILogger<SrgController> logger;
        private string baseUrl;

        public SrgController(IBrandContainerService brandService, ILogger<SrgController> logger)
        {
            this.brandService = brandService;
            this.logger = logger;

            this.baseUrl =
                            ContainerContext
                            .Current
                            .Configuration
                            .Global
                            .Containers
                            .Where(connection => connection.Key == Constants.Containers.Srg)
                            .First()
                            .Url;
        }

        private string ApplyHostSpec(string str)
        {
            return str.Replace(hostSpecMarker, baseUrl);
        }


        [HttpGet]
        [Route($"/{signalRJsResponseFileName}")]
        public async Task<FileContentResult> SignalRJs()
        {
            var lines = await IO.File.ReadAllLinesAsync(signalRJsFileName);

                        var linesCount = lines.Length;

            for (var i = 0; i < linesCount; i++)
            {
                lines[i] = ApplyHostSpec(lines[i]);
            }            

            var str = string.Join("\r\n", lines);

            var bytes = System.Text.Encoding.UTF8.GetBytes(str);

            var mimeType = "application/javascript";

            var result = new FileContentResult(bytes, mimeType)
            {
                FileDownloadName = signalRJsResponseFileName
            };

            return result;
        }

        [HttpGet]
        [Route($"/Test.html")]
        public async Task<ContentResult> TestHtml([FromQuery] string hubName)
        {
            var result = new ContentResult();

            var fileName = string.Format(htmlFileName, hubName);

            var text = await IO.File.ReadAllTextAsync(fileName);            

            result.Content = this.ApplyHostSpec(text);
            result.ContentType = "text/html";

            return result;
        }

        [HttpPost]
        [Route("/SendPesho")]
        public async void SendMessageToPesho(string message)
        {
            await MasterHubDispatcher.Pesho.SendMessage("Admin to Pesho Hub!!!", message);
        }

        [HttpPost]
        [Route("/SendGosho")]
        public async void SendMessageToGosho(string message)
        {
            await MasterHubDispatcher.Gosho.SendMessage("Admin to Gosho Hub!!!", message);
        }

        [HttpGet]
        public object GetHubConnections()
        {
            var result = new
            {
                Pesho = MasterHubDispatcher.Pesho.Connections,
                Gosho = MasterHubDispatcher.Gosho.Connections
            };

            return result;
        }
    }
}
