namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Nest;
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
                using (HttpClient httpClient = new HttpClient())
                {
                    string apiUrl = NetPath.Combine(IoUrl, $"exchange/emailValidation/{email}");

                    HttpResponseMessage response = await httpClient.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        return this.Ok();
                    }
                    else if (response.StatusCode == HttpStatusCode.BadRequest)
                    {
                        string responseContent = await response.Content.ReadAsStringAsync();
                        JObject responseObject = JObject.Parse(responseContent);
                        return this.BadRequest(responseObject);
                    }
                    else
                    {
                        return this.NotFound("Something's wrong!");
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                // Handle exceptions related to the HTTP request
                return BadRequest("Error while making the request: " + ex.Message);
            }
        }
    }
}
