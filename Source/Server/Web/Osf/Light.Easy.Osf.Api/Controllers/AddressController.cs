namespace Light.Easy.Osf.Api.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Filters;
    using Light.Easy.Osf.Domain.AddressModels;
    using System.IO;
    using System.Net.Http;

    public class AddressController : ApiController
    {
        private const string Address = nameof(Address);
        private const string GetSearchUrl = nameof(Search); //Address + PathSeparator +
        private const string GetFileUrl = nameof(File);
        private readonly IAddressService service;

        public AddressController(IAddressService service)
        {
            this.service = service;
        }



        [HttpGet(GetSearchUrl)] // /address/search?
        public async Task<IActionResult> Search([FromQuery] AddressRequestModel model)
        {
            var res = await this.service.GetAddress(model, (Address + PathSeparator + GetSearchUrl).ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res);
        }


        [HttpGet(GetFileUrl)] //address/file?city=Gr
        public async Task<IActionResult> File([FromQuery] AddressRequestModel model)
        {
            var res = await this.service.GetCity(model);
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res);
        }
    }
}
