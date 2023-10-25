namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Web.IO.Abstractions;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using static Light.Easy.Domain.Common.Constants;

    [ApiController]
    [Authorize(Policy = Policies.Authenticated)]
    public class ValidationController : Controller
    {
        //private readonly IExchangeService exchangeService;
        //private readonly IBus bus;

        //public ValidationController(IExchangeService exchangeService, IBus bus)
        //{
        //    this.exchangeService = exchangeService;
        //    this.bus = bus;
        //}

        //[HttpGet]
        //[Route("~/[controller]/[action]/{email}")]

        //public async Task<IActionResult> EmailValidator(string email)
        //{
        //    var emailValidate = await this.exchangeService.EmailValidator(email);
        //    if (emailValidate != null)
        //    {
        //        return this.BadRequest(emailValidate);
        //    }

        //    return this.Ok();
        //}
    }
}
