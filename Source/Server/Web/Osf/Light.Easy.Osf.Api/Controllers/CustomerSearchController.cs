namespace Light.Easy.Osf.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Filters;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Microsoft.AspNetCore.Mvc;

    public class CustomerSearchController : ApiController
    {
        private const string GetSearchUrl = nameof(Search);
        private const string GetLegacyUrl = nameof(Legacy);
        private const string GetLegacyMobileUrl = nameof(Search) + PathSeparator + nameof(Legacy) + PathSeparator + nameof(Mobile);
        private const string GetLegacyFixedUrl = nameof(Search) + PathSeparator + nameof(Legacy) + PathSeparator + nameof(Fixed);
        private const string GetLegacyCableUrl = nameof(Search) + PathSeparator + nameof(Legacy) + PathSeparator + nameof(Cable);

        private readonly ICustomerSearchService service;

        public CustomerSearchController(ICustomerSearchService service)
        {
            this.service = service;
        }

        [HttpGet(GetSearchUrl)] // /customersearch/search?
        public async Task<IActionResult> Search([FromQuery] CustomerRequestModel model)
        {
            var res = await this.service.GetCustomers(model, PathSeparator + GetSearchUrl.ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Data);
        }

        [HttpGet(GetLegacyUrl)] // /customersearch/search/legacy?
        public async Task<IActionResult> Legacy([FromQuery] CustomerLegacyRequestModel model)
        {
            var res = await this.service.GetCustomerLegacy(model, PathSeparator + GetLegacyUrl.ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Data);
        }

        [HttpGet(GetLegacyMobileUrl)] // /customersearch/search/legacy/mobile?
        public async Task<IActionResult> Mobile([FromQuery] CustomerLegacyMobileRequestModel model)
        {
            var res = await this.service.GetCustomerLegacyMobile(model, PathSeparator + GetLegacyMobileUrl.ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Data);
        }

        [HttpGet(GetLegacyFixedUrl)] // /customersearch/search/legacy/fixed?
        public async Task<IActionResult> Fixed([FromQuery] CustomerLegacyFixedRequestModel model)
        {
            var res = await this.service.GetCustomerLegacyFixed(model, PathSeparator + GetLegacyFixedUrl.ToLower());
            if (res.Error != null)
            {
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Data);
        }

        //[HttpGet(GetLegacyCableUrl)]
        //[ProducesResponseType((int)HttpStatusCode.NotFound)]// /customersearch/search/legacy/cable?
        //public async Task<object> Cable([FromQuery] CustomerLegacyCableRequestModel model)
        //  => await this.service.GetCustomerLegacyCable(model, PathSeparator + GetLegacyCableUrl.ToLower());

        [HttpGet(GetLegacyCableUrl)] // /customersearch/search/legacy/cable?
        [ValidateModel]
        public async Task<IActionResult> Cable([FromQuery] CustomerLegacyCableRequestModel model)
        {
            var res = await this.service.GetCustomerLegacyCable(model, PathSeparator + GetLegacyCableUrl.ToLower());
            //if (res == null)// no option to be null
            //{
            //    throw new EasyException(ErrorCodes.Container.Osf.OsfNullResponse); // Here is one return type
            //}
            if (res.Error != null)
            {
                //dont return inner -there is info for whole the request
                return StatusCode(res.Error.Status, res.Error.Detail.Text);
            }
            return Ok(res.Data);
        }
    }

}
