namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Filters;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class CustomerSearchController : ApiController
    {
        private const string GetSearchUrl = nameof(Search);
        private const string GetLegacyUrl = nameof(Search) + PathSeparator + nameof(Legacy);
        private const string GetAutoUrl = nameof(Search) + PathSeparator + nameof(Auto);
        private const string GetLegacyMobileUrl = nameof(Search) + PathSeparator + nameof(Legacy) + PathSeparator + nameof(Mobile);
        private const string GetLegacyFixedUrl = nameof(Search) + PathSeparator + nameof(Legacy) + PathSeparator + nameof(Fixed);
        private const string GetLegacyCableUrl = nameof(Search) + PathSeparator + nameof(Legacy) + PathSeparator + nameof(Cable);

        private readonly ICustomerSearchService service;
        private readonly IOsfCustomerService osfCustomerService;

        public CustomerSearchController(
            ICustomerSearchService service,
            IOsfCustomerService osfCustomerService)
        {
            this.service = service;

            this.osfCustomerService = osfCustomerService;
        }

        [HttpGet(GetSearchUrl)] // /customersearch/search?
        [ValidateModel]
        public async Task<IActionResult> Search([FromQuery] CustomerRequestModel model)
        {
            var res = await this.service.GetCustomers(model, PathSeparator + GetSearchUrl.ToLower());
            if (res.Error != null)
            {
                return this.StatusCode(res.Error.Status, res.Error.Detail.Text);
            }

            return this.Ok(res.Data);
        }

        [HttpPost(GetAutoUrl)] // /customersearch/search/legacy?
        [ValidateModel]
        public async Task<IActionResult> Auto(CustomerDTO model)
        {
            var res = await this.osfCustomerService.Load(BrandKeys.Vodafone, new OperationContext() { Model = model });

            return this.Ok(res);
        }

        [HttpGet(GetLegacyUrl)] // /customersearch/search/legacy?
        [ValidateModel]
        public async Task<IActionResult> Legacy([FromQuery] CustomerLegacyRequestModel model)
        {
            var res = await this.service.GetCustomerLegacy(model, PathSeparator + GetLegacyUrl.ToLower());
            if (res.Error != null)
            {
                return this.StatusCode(res.Error.Status, res.Error.Detail.Text);
            }

            return this.Ok(res.Data);
        }

        [HttpGet(GetLegacyMobileUrl)] // /customersearch/search/legacy/mobile?
        [ValidateModel]
        public async Task<IActionResult> Mobile([FromQuery] CustomerLegacyMobileRequestModel model)
        {
            var res = await this.service.GetCustomerLegacyMobile(model, PathSeparator + GetLegacyMobileUrl.ToLower());
            if (res.Error != null)
            {
                return this.StatusCode(res.Error.Status, res.Error.Detail.Text);
            }

            return this.Ok(res.Data);
        }

        [HttpGet(GetLegacyFixedUrl)] // /customersearch/search/legacy/fixed?
        [ValidateModel]
        public async Task<IActionResult> Fixed([FromQuery] CustomerLegacyFixedRequestModel model)
        {
            var res = await this.service.GetCustomerLegacyFixed(model, PathSeparator + GetLegacyFixedUrl.ToLower());

            if (res.Error != null)
            {
                return this.StatusCode(res.Error.Status, res.Error.Detail.Text);
            }

            return this.Ok(res.Data);
        }

        [HttpGet(GetLegacyCableUrl)] // /customersearch/search/legacy/cable?
        [ValidateModel]
        public async Task<IActionResult> Cable([FromQuery] CustomerLegacyCableRequestModel model)
        {
            var res = await this.service.GetCustomerLegacyCable(model, PathSeparator + GetLegacyCableUrl.ToLower());
            if (res.Error != null)
            {
                // dont return inner -there is info for whole the request
                return this.StatusCode(res.Error.Status, res.Error.Detail.Text);
            }

            return this.Ok(res.Data);
        }
    }
}
