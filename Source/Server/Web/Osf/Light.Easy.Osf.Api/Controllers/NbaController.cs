namespace Light.Easy.Osf.Api.Controllers
{
    using Amazon.Runtime.Internal.Transform;
    using Azure.Core;
    using Light.Easy.Domain;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Osf.Domain.getNBAModels;
    using Light.Easy.Osf.Domain.GetNBAModels;
    using Light.Easy.Web.Otelo.Domain.Model.Base;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Security.Cryptography.Xml;
    using System.Text;
    using System.Text.Json;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class NbaController : ApiController
    {
        private readonly IMongoService mongoService;

        public NbaController(IMongoService mongoService)
        {
            this.mongoService = mongoService;
        }

        // g.p. may need to receive more info from body and make the method post
        [HttpGet("[action]/{outcome}/{nbaId}")]
        public async Task<IActionResult> ProcessFeedback(string outcome, string nbaId)
        {
            // Outcome - > Accepted, ContractSummary, SubmitOrder

            // void response for now. Should be changed when vf's response is correct
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    var entity = await this.mongoService.FindByIndexAsync<RankedResult, string>(nameof(RankedResult.NBAOfferID), nbaId);

                    if (entity == null)
                    {
                        throw new EasyException(ErrorCodes.Container.Osf.OsfNbaMongoEntityNotFound);
                    }

                    var rankedResult = MappingProfile.MapperInstance.Map<RankedResultResponse>(entity);

                    if (rankedResult == null)
                    {
                        throw new EasyException(ErrorCodes.Container.Osf.OsfNbaMongoEntityMappingError);
                    }

                    rankedResult.VOID = "99999999";
                    rankedResult.InteractionID = "123456";

                    var data = new NbaResult
                    {
                        OrderID = Guid.NewGuid().ToString(),
                        Outcome = outcome,
                        RankedResults = new List<RankedResultResponse> { rankedResult },
                    };

                    var json = JsonConvert.SerializeObject(data, new JsonSerializerSettings
                    {
                        ContractResolver = new DefaultContractResolver()
                        {
                            NamingStrategy = new PascalCaseNamingStrategy()
                        }
                    });
                    var endpoint = "https://proxy.vf-easy.de:8000/ligproxy/nba/prod/vf/de/lig3/eecc/pega/ProcessFeedback";

                    // g.p. not using NetHelper because it causes problems with this request
                    var request = (HttpWebRequest)WebRequest.Create(endpoint);
                    request.Method = HttpMethods.Post;
                    request.Accept = "*/*";
                    request.ContentType = "application/json; charset=utf-8";
                    request.Headers.Add("Accept-Encoding", "gzip, deflate, br");
                    request.Headers.Add("X-MCCM-CorrelationID", Guid.NewGuid().ToString());
                    request.Headers.Add("X-Request-Id", Guid.NewGuid().ToString());
                    request.Headers.Add("Content-Length", json.Length.ToString());
                    request.Headers.Add("X-MCCM-UseCase", "OSF_ProcessFeedback");
                    request.Headers.Add("Host", "proxy.vf-easy.de:8000");

                    var sw = new StreamWriter(request.GetRequestStream());
                    await sw.WriteAsync(json);
                    sw.Close();
                    var res = await request.GetResponseAsync();

                    using var sr = new StreamReader(res.GetResponseStream());
                    var raw = sr.ReadToEnd();

                    sr.Close();

                    return new VoidResponseDTO();

                }, null, null);
        }
    }
}
