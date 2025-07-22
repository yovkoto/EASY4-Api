namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.PcatEx;
    using Microsoft.AspNetCore.Mvc;
    using System.IO;
    using System.Threading.Tasks;

    [Route("[controller]")]
    public class PcatExController : ApiController
    {
        private readonly IPcatExService service;

        public PcatExController(IPcatExService service)
        {
            this.service = service;
        }

        [HttpGet("[action]")] // version
        public async Task<IActionResult> Version([FromQuery] PcatExVersionRequestModel model)
        {
            var res = await this.service.GetVersion(model);
            if (res.Error != null)
            {
                return this.StatusCode(res.Error.Status, res.Error.Detail.Text);
            }

            return this.Ok(res.Data);
        }

        [HttpGet("version/mobile")]
        public async Task<IActionResult> Mobile([FromQuery] PcatExVersionRequestModel model)
        {
            var res = await this.service.GetVersionMobile(model);
            if (res.Error != null)
            {
                return this.StatusCode(res.Error.Status, res.Error.Detail.Text);
            }

            return this.Ok(res.Data);
        }

        [HttpGet("version/cable")]
        public async Task<IActionResult> Cable([FromQuery] PcatExVersionRequestModel model)
        {
            var res = await this.service.GetVersionCable(model);
            if (res.Error != null)
            {
                return this.StatusCode(res.Error.Status, res.Error.Detail.Text);
            }

            return this.Ok(res.Data);
        }

        [HttpGet("version/fixed")] // version/fixed
        public async Task<IActionResult> Fixed([FromQuery] PcatExVersionRequestModel model)
        {
            var res = await this.service.GetVersionFixed(model);
            if (res.Error != null)
            {
                return this.StatusCode(res.Error.Status, res.Error.Detail.Text);
            }

            return this.Ok(res.Data);
        }

        [HttpGet("[action]")] // catalog
        public async Task<IActionResult> Catalog([FromQuery] PcatExVersionRequestModel model)
        {
            var resp = await this.service.GetCatalog(model);

            // if (res.Error != null)
            // {
            //    return StatusCode(res.Error.Status, res.Error.Detail.Text);
            // }
            // return Ok(res.Data as PcatExCatalogResponseModel);
            string fileName = "pcat.json";

            if (model.osfChannel == Domain.Constants.OsfChannels.Retail)
            {
                fileName = Domain.Constants.OsfChannels.RetailJsonFileName;
            }
            else if (model.osfChannel == Domain.Constants.OsfChannels.Telesales)
            {
                fileName = Domain.Constants.OsfChannels.Telesales;
            }

            return this.File(resp.Data as Stream, "application/octet-stream", fileName);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> Process([FromQuery] PcatExVersionRequestModel model)
        {
            var res = await this.service.Process(model);
            if (res.Error != null)
            {
                return this.StatusCode(res.Error.Status, res.Error.Detail.Text);
            }

            return this.Ok(res.Raw);
        }
    }
}
