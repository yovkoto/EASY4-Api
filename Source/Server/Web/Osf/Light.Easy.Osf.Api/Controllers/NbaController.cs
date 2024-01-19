namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Shared.Controllers;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    public class NbaController : ApiController
    {
        [HttpGet("[action]/{outcome}")]
        public IActionResult ProcessFeedback(string outcome)
        {
            // Outcome - > Accepted, ContractSummary, SubmitOrder
            // Eventually call https://proxy.vf-easy.de:8000/ligproxy/nba/prod/vf/de/lig3/eecc/pega/ProcessFeedback
            return Ok(outcome);
        }
    }

    // Rename and receive from ProcessFeedback's body
    public class RequestModel
    {
        public string Msisdn { get; set; }

        public string NbaOfferId { get; set; }
    }
}
