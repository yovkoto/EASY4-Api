namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Osf.Domain;
    using Light.Easy.Osf.Domain.getNBAModels;
    using Light.Easy.Osf.Domain.GetNBAModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Options;
    using MongoDB.Driver;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;
    using static Light.Easy.Domain.Common.Constants;

    public class NbaController : ApiController
    {
        private readonly OsfSettings settings;
        private readonly IMongoService mongoService;

        public NbaController(IMongoService mongoService, IOptionsMonitor<OsfSettings> settings)
        {
            this.mongoService = mongoService;
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ProcessFeedback(NbaProcessFeedbackRequest model)
        {
            // Outcome - > Accepted, ContractSummary, SubmitOrder

            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    model.Msisdn = MsisdnHelper.ToGermanMobile(model.Msisdn);
                    var principal = EasyPrincipal.FromContext(this.HttpContext);

                    // BrandApiHelper logging

                    var mongoFilter = Builders<RankedResult>.Filter.Eq(nameof(RankedResult.NBAOfferID), model.NbaId) &
                        Builders<RankedResult>.Filter.Eq(nameof(RankedResult.Msisdn), model.Msisdn) &
                        Builders<RankedResult>.Filter.Eq(nameof(RankedResult.Void), principal.VoId);

                    var entity = (await this.mongoService.FilterAsync(mongoFilter)).FirstOrDefault();

                    if (entity == null)
                    {
                        throw new EasyException(ErrorCodes.Mongo.EntityNotFound);
                    }

                    var rankedResult = MappingProfile.MapperInstance.Map<RankedResultResponse>(entity);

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
                    request.Accept = HttpContentType.Any;
                    request.ContentType = HttpContentType.ApplicationJsonUTF;
                    request.Headers.Add(HttpHeaders.ContentLength, json.Length.ToString());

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
