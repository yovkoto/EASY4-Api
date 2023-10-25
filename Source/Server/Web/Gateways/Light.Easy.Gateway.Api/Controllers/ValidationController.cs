namespace Light.Easy.Gateway.Api.Controllers
{
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Web.IO.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("[controller]/[action]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class ValidationController
    {
        private readonly IExchangeService exchangeService;

        public ValidationController(IExchangeService exchangeService)
        {
            this.exchangeService = exchangeService;
        }

        public async Task<HttpResponseMessage> EmailValidator(string email)
        {
            var emailValidate = await this.exchangeService.EmailValidator(email);
            if (emailValidate != null)
            {
                var response = new HttpResponseMessage(HttpStatusCode.BadRequest);
                response.Content = new StringContent(emailValidate);
                return response;
            }

            // If emailValidate is null, return an OK response.
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

    }
}
