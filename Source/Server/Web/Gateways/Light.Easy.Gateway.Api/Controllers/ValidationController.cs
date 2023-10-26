namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Error;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Nest;
    using static Light.Easy.Core.Storage.Azure.Domain.Constants;

    [ApiController]
    [Authorize(Policy = Policies.Authenticated)]
    public class ValidationController : Controller
    {

        //    [HttpGet]
        //    [Route("~/[controller]/[action]/{email}")]

        //    public async Task<IActionResult> EmailValidator(string email)
        //    {
        //        HttpWebRequest objRequest = (HttpWebRequest)WebRequest.Create($"http://localhost:5017/exchange/emailValidation/{email}");

        //        return objRequest.
        //    }
    }
}
