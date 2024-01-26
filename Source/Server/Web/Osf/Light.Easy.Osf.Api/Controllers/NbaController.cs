namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Osf.Domain;
    using Light.Easy.Osf.Domain.getNBAModels;
    using Light.Easy.Osf.Domain.GetNBAModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;

    public class NbaController : ApiController
    {
        private readonly OsfSettings settings;
        private readonly IMongoService mongoService;

        public NbaController(IMongoService mongoService, IOptionsMonitor<OsfSettings> settings)
        {
            this.mongoService = mongoService;
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
        }

        // g.p. may need to receive more info from body and make the method post
        [HttpPost("[action]")]
        public async Task<IActionResult> ProcessFeedback(NbaProcessFeedbackRequest model)
        {
            // Outcome - > Accepted, ContractSummary, SubmitOrder

            // void response for now. Should be changed when vf's response is correct
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    var principal = EasyPrincipal.FromContext(this.HttpContext);
                    //msisdn+nbaofferid+void
                    
                    var entity = await this.mongoService.FindByIndexAsync<RankedResult, string>(nameof(RankedResult.NBAOfferID), model.NbaId);
                    var rankedResult = MappingProfile.MapperInstance.Map<RankedResultResponse>(entity);
                    rankedResult.VOID = principal.VoId;
                    rankedResult.InteractionID = "123456";

                    var data = new NbaResult
                    {
                        OrderID = Guid.NewGuid().ToString(),
                        Outcome = model.Outcome,
                        RankedResults = new List<RankedResultResponse> { rankedResult },
                    };

                    await this.mongoService.AddAsync(data);

                    var json = JsonConvert.SerializeObject(data, new JsonSerializerSettings
                    {
                        ContractResolver = new DefaultContractResolver()
                        {
                            NamingStrategy = new PascalCaseNamingStrategy()
                        }
                    });

                    // g.p. not using NetHelper because it causes problems with this request
                    var request = (HttpWebRequest)WebRequest.Create(this.settings.ProcessFeedback.Url);
                    request.Method = HttpMethods.Post;
                    request.Accept = "*/*";
                    request.ContentType = "application/json; charset=utf-8";
                    request.Headers.Add("Content-Length", json.Length.ToString());

                    foreach (var header in this.settings.ProcessFeedback.Headers)
                    {
                        request.Headers.Add(header.Key, header.Value);
                    }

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
