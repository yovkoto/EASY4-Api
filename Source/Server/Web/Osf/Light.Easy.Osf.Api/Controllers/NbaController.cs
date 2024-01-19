namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Osf.Domain.getNBAModels;
    using Light.Easy.Osf.Domain.GetNBAModels;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class NbaController : ApiController
    {
        private readonly IMongoService mongoService;

        public NbaController(IMongoService mongoService)
        {
            this.mongoService = mongoService;
        }

        [HttpGet("[action]/{outcome}/{nbaId}")]
        public async Task<IActionResult> ProcessFeedback(string outcome, string nbaId)
        {
            // Outcome - > Accepted, ContractSummary, SubmitOrder
            // Eventually call https://proxy.vf-easy.de:8000/ligproxy/nba/prod/vf/de/lig3/eecc/pega/ProcessFeedback


            // THE WHOLE PROCESS SHOULD BE TESTEEEEEEEEEEEEEEEEEEEEEED
            var entity = await this.mongoService.FindByIndexAsync<RankedResult, string>(nameof(nbaId), nbaId);
            var a = MappingProfile.MapperInstance.Map<RankedResultResponse>(entity);
            var response = new NbaResult
            {
                OrderId = Guid.NewGuid().ToString(),
                Outcome = outcome,
                RankedResults = new List<RankedResultResponse> { a },
            };
            return Ok(response);
        }
    }
}
