namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Gateway.Domain.Response;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json.Linq;
    using System.Linq;
    using System.Net.Http;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Roles;

    [Route("[controller]")]
    [AuthorizeRoles(E3User)]
    public class TemoController : EasyBaseController
    {
        private readonly IBrandApiService brandApiService;
        private readonly IConfiguration configuration;

        public TemoController(IBrandApiService brandApiService, IConfiguration configuration)
        {
            this.brandApiService = brandApiService;
            this.configuration = configuration;
        }

        /// <summary>
        /// Will achieve https://lightds.atlassian.net/browse/TEMO-97.
        /// </summary>
        /// <param name="appointmentId"></param>
        /// <returns></returns>                                     
        [HttpPost("[action]/{appointmentId}")]
        public async Task<IActionResult> Confirm(int appointmentId)
        {
            var token = this.Request.Headers.FirstOrDefault(x => x.Key == Constants.HttpHeaders.Authorization).Value;

            if (string.IsNullOrWhiteSpace(token))
            {
                return this.Unauthorized();
            }

            string searchId = ContainerContext.Current.Configuration.Mode == EMode.dev ? "baseInt" : "baseProd";

            var interfaces = this.configuration.GetSection("Easy:Local:Interfaces").GetChildren();

            string baseUrl = string.Empty;

            foreach (var inter in interfaces)
            {
                var id = inter.GetSection("Id").Value;

                if (id == searchId)
                {
                    baseUrl = inter.GetSection("Url").Value;
                    break;
                }
            }

            var principal = EasyPrincipal.FromContext(this.HttpContext);

            var response = await this.brandApiService.RunAsync<TemoConfirmResponse, TemoConfirmRoot>(new ApiRequest
            {
                Url = $"{baseUrl}/appointments/{appointmentId}/confirm",
                Method = HttpMethod.Post,
                Headers = new System.Collections.Generic.Dictionary<string, string>
                {
                    { Constants.HttpHeaders.Authorization, token },
                    { Constants.HttpHeaders.Accept, "*/*" },
                },
                AuthRequired = true,
                SuccessCodes = new int[] { 200 },
                Principal = principal,
                NoBrandRelatedRequest = true,
                Model = new
                {
                    Status = "VVL_EXECUTED"
                },
                Operation = new OperationContext()
                {
                    Principal = principal
                },
            });

            return this.Ok(JObject.Parse(response.Result.Raw));
        }
    }
}
