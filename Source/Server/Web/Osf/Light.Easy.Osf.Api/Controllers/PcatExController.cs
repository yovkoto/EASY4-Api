namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.PcatEx;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;

    [Route("[controller]")]
    public class PcatExController : ApiController
    {
        private const string GetVersionUrl = nameof(Version);
        private const string GetVersionMobileUrl = GetVersionUrl + PathSeparator + nameof(Mobile);
        private const string GetVersionCableUrl = GetVersionUrl + PathSeparator + nameof(Cable);
        private const string GetVersionFixedUrl = GetVersionUrl + PathSeparator + nameof(Fixed);

        private readonly IPcatExService service;

        public PcatExController(IPcatExService service)
        {
            this.service = service;
        }

        [HttpGet]
        [HttpGet(GetVersionUrl)] //version
        public async Task<object> Version([FromQuery] PcatExVersionRequestModel model)
           => await this.service.GetVersion(model, PathSeparator + GetVersionUrl.ToLower());


        [HttpGet]
        [HttpGet(GetVersionMobileUrl)] //version/mobile
        public async Task<object> Mobile([FromQuery] PcatExVersionRequestModel model)
            => await this.service.GetVersionMobile(model, PathSeparator + GetVersionMobileUrl.ToLower());

        [HttpGet]
        [HttpGet(GetVersionCableUrl)] //version/cable
        public async Task<object> Cable([FromQuery] PcatExVersionRequestModel model)
            => await this.service.GetVersionCable(model, PathSeparator + GetVersionCableUrl.ToLower());

        [HttpGet]
        [HttpGet(GetVersionFixedUrl)] //version/fixed
        public async Task<object> Fixed([FromQuery] PcatExVersionRequestModel model)
           => await this.service.GetVersionFixed(model, PathSeparator + GetVersionFixedUrl.ToLower());


    }
}
