namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json.Linq;
    using static Light.Easy.Core.Storage.Azure.Domain.Constants;
    using static Light.Easy.Domain.Common.Constants;

    [ApiController]
    [Authorize(Policy = Policies.Authenticated)]
    public class ValidationController : Controller
    {
        private static readonly string IoUrl = ContainerContext.Current.GetContainer(Containers.Io).Url;

        [HttpGet]
        [Route("~/[controller]/[action]/{email}")]
        public async Task<IActionResult> EmailValidator(string email)
        {
            try
            {
                string apiUrl = NetPath.Combine(IoUrl, $"exchange/emailValidation/{email}");

                var response = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Get,
                    Url = apiUrl,
                });

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return this.Ok();
                }
                else if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    string responseContent = response.Raw;
                    JObject responseObject = JObject.Parse(responseContent);
                    return this.BadRequest(responseObject);
                }
                else
                {
                    return this.NotFound("Something's wrong!");
                }
            }
            catch (HttpRequestException ex)
            {
                // Handles exceptions related to the HTTP request
                return this.BadRequest("Error while making the request: " + ex.Message);
            }
        }
    }
}
