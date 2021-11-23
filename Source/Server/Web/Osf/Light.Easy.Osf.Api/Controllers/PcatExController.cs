namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.PCat;
    using Light.Easy.Osf.Domain.PcatEx;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using System.Threading.Tasks;

    [Route("[controller]")]
    public class PcatExController : ApiController
    {
        private const string GetCatalogUrl = nameof(Catalog);
        private const string GetVersionUrl = nameof(Version);
        private const string GetVersionMobileUrl = GetVersionUrl + PathSeparator + nameof(Mobile);
        private const string GetVersionCableUrl = GetVersionUrl + PathSeparator + nameof(Cable);
        private const string GetVersionFixedUrl = GetVersionUrl + PathSeparator + nameof(Fixed);

        private readonly IPcatExService service;

        public PcatExController(IPcatExService service)
        {
            this.service = service;
        }

        [HttpGet(GetVersionUrl)] //version
        public async Task<IActionResult> Version([FromQuery] PcatExVersionRequestModel model)
        {
            var res = await this.service.GetVersion(model, PathSeparator + GetVersionUrl.ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Data);
        }

        [HttpGet(GetVersionMobileUrl)] //version/mobile
        public async Task<IActionResult> Mobile([FromQuery] PcatExVersionRequestModel model)
        {
            var res = await this.service.GetVersionMobile(model, PathSeparator + GetVersionMobileUrl.ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Data);
        }

        [HttpGet(GetVersionCableUrl)] //version/cable
        public async Task<IActionResult> Cable([FromQuery] PcatExVersionRequestModel model)
        {
            var res = await this.service.GetVersionCable(model, PathSeparator + GetVersionCableUrl.ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Data);
        }

        [HttpGet(GetVersionFixedUrl)] //version/fixed
        public async Task<IActionResult> Fixed([FromQuery] PcatExVersionRequestModel model)
        {
            var res = await this.service.GetVersionFixed(model, PathSeparator + GetVersionFixedUrl.ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Data);
        }

        [HttpGet(GetCatalogUrl)] //catalog
        public async Task<IActionResult> Catalog([FromQuery] PcatExVersionRequestModel model)
        {
            var res = await this.service.GetCatalog(model, PathSeparator + GetCatalogUrl.ToLower());
            //if (res.Error != null)
            //{
            //    return StatusCode(res.Error.Status, res.Error.Detail.Text);
            //}
            //return Ok(res.Data as PcatExCatalogResponseModel);
            string fileName = "pcat.json";

            if (model.osfChannel == Domain.Constants.OsfChannels.Retail)
            {
                fileName = Domain.Constants.OsfChannels.RetailFileName;
            }
            else if (model.osfChannel == Domain.Constants.OsfChannels.Telesales)
            {
                fileName = Domain.Constants.OsfChannels.Telesales;
            }

            return File(System.Text.Encoding.Default.GetBytes(JsonConvert.SerializeObject(res)), "application/octet-stream", fileName);
        }


        [HttpGet("[action]")]
        public async Task<IActionResult> Process([FromQuery] PcatExVersionRequestModel model)
        {
            var res = await this.service.Process(model, PathSeparator + GetVersionUrl.ToLower(), PathSeparator + GetCatalogUrl.ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Raw);
        }
    }
}
