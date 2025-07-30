namespace Light.Easy.Srg.Web.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using Light.Easy.Srg.Web.Hubs;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Threading.Tasks;
    using IO = System.IO;

    [ApiController]
    [Route("[controller]/[action]")]
    public class SrgController : Controller
    {
        const string SignalRJsFileName = "Scripts/signalRRoutines.js";
        const string SignalRJsResponseFileName = "signalRRoutines.js";

        const string HtmlFileName = "HTML/Test{0}.HTML";

        const string HostedResourcesUrlPlaceholderMarker = "[HOSTSPEC]";

        private IBrandContainerService brandService;
        private readonly ILogger<SrgController> logger;

        private string hostedResourcesUrl;

        private string HostedResourcesUrl
        {
            get
            {
                if (string.IsNullOrWhiteSpace(this.hostedResourcesUrl))
                {
                    this.hostedResourcesUrl = ContainerContext.Current.Configuration.Global.SRG.HostedResourcesUrl;
                }

                return this.hostedResourcesUrl;
            }
        }

        public SrgController(IBrandContainerService brandService, ILogger<SrgController> logger)
        {
            this.brandService = brandService;
            this.logger = logger;
        }

        private string ApplyHostSpec(string str)
        {
            return str.Replace(HostedResourcesUrlPlaceholderMarker, HostedResourcesUrl);
        }


        [HttpGet]
        [Route($"/{SignalRJsResponseFileName}")]
        public async Task<FileContentResult> SignalRJs()
        {
            var lines = await IO.File.ReadAllLinesAsync(SignalRJsFileName);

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
                FileDownloadName = SignalRJsResponseFileName
            };

            return result;
        }

        [HttpGet]
        [Route($"/Test.html")]
        public async Task<ContentResult> TestHtml([FromQuery] string hubName)
        {
            var result = new ContentResult();

            var fileName = string.Format(HtmlFileName, hubName);

            var text = await IO.File.ReadAllTextAsync(fileName);

            result.Content = this.ApplyHostSpec(text);
            result.ContentType = "text/html";

            return result;
        }

        [HttpGet]
        public object GetStatus()
        {
            var result = new
            {
                AvlState = HubProvider.AvailabillitySender.State(),
                SRBState = HubProvider.SRBSender.State()
            };

            return result;
        }

        [HttpPost]
        public async Task SRB(SRBPushModel pushModel)
        {
            await HubProvider.SRBSender.RelayAsync(pushModel);
        }
    }
}
