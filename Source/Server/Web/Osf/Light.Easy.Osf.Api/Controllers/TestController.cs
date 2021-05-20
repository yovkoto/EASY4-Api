namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.SessionModels;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;
    using System.Linq;

    [Route("[controller]")]
    public class TestController : EasyBaseController
    {
        private readonly ISessionService sessionService;

        private List<string> environments = new List<string>() { "test" , "dev" , "preprod" };

        private Dictionary<string, RemoteAuth> auth = new Dictionary<string, RemoteAuth>();

        private Dictionary<string, RemoteApi> api = new Dictionary<string, RemoteApi>();

        public TestController(ISessionService sessionService)
        {
            this.sessionService = sessionService;

            this.auth.Add(environments[0], new RemoteAuth() { 
                Url = "https://dxl-test.auth.eu-central-1.amazoncognito.com/oauth2/token",
                ClientId = "2u9l40tk1qgs2i0d1e1bba7ctu",
                Auth = "Basic MnU5bDQwdGsxcWdzMmkwZDFlMWJiYTdjdHU6MXZpNjhlaGFtZ2F1bjVuYjZ0MWk5OGltMDBza21zbjQyODhzOGRhdmh2a21kYWdrMTB0aQ=="
            });

            this.auth.Add(environments[1], new RemoteAuth()
            {
                Url = "https://dxl-dev.auth.eu-central-1.amazoncognito.com/oauth2/token",
                ClientId = "5ds3qn7d0p7qm94oemgs3u92op",
                Auth = "Basic NWRzM3FuN2QwcDdxbTk0b2VtZ3MzdTkyb3A6M2phZmNhYjk1dnZrZWI3YWs1MThqdTY3NXRnZGYyYnN0YmxuNTlvMDNlaHJpaW5zOGZv"
            });

            this.auth.Add(environments[2], new RemoteAuth()
            {
                Url = "https://dxl-preprod.auth.eu-central-1.amazoncognito.com/oauth2/token",
                ClientId = "5coq7q7ugrpu0cp1c4i43a4hh",
                Auth = "Basic NWNvcTdxN3VncnB1MGNwMWM0aTQzYTRoaDpwNmF0c25yczF2c250cHA5NjRybjhlb3V1ZG02Ym1tb3A2Nmo5ZjkwZjBycW52bTg1dDY="
            });

            this.api.Add(environments[0], new RemoteApi() { 
                Url = "https://proxy.tradelight.net/dxl/test/", 
                ApiKeyIB = "jceyWANN0Rltj3IS6REeBF5pngKbCMbb",
                ApiKeySC = "LXVi5rutkatPaR87wYjaYRf0kF9ey0qc"
            });

            this.api.Add(environments[1], new RemoteApi()
            {
                Url = "https://proxy.tradelight.net/dxl/dev/", 
                ApiKeyIB = "6qzLskMfWggMh6V6yXa3seGCpOhWQKP2",
                ApiKeySC = "fVJcmCUtTDI4B5jsR2Rz1dE9vj6ISWML"
            });

            this.api.Add(environments[2], new RemoteApi()
            {
                Url = "https://proxy.tradelight.net/dxl/preprod/", 
                ApiKeyIB = "51mjQDjnpYXqo5tZ6mPUTXP20HxWzVf8",
                ApiKeySC = "FfufPAtnhzZxfPdE1UVJaS7T6USXJjrB"
            });
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> Check(string values) { 
            List<string> ids = values.Split(';').ToList();

            List<CheckResult> results = new List<CheckResult>();

            List<string> searchApiSC = new List<string>() { "search", "search/legacy", "search/legacy/mobile", "search/legacy/cable", "search/legacy/fixed" };

            List<string> searchApiIB = new List<string>() { "installedbase", "search/installedbase", "legacy/mobile/search/installedbase" };

            NetResult res = null;

            foreach (var a in this.auth)
            {
                await this.GetToken(a.Value, results);
            }

            foreach (var id in ids)
            {
                CheckResult r = new CheckResult() { 
                    Id = id,
                    
                    Results = new List<CheckResultEnv>()
                };

                foreach (var a in this.auth)
                {
                    var api = this.api[a.Key];

                    foreach (var s in searchApiIB)
                    {
                        res = NetHelper.Run(new NetRequest()
                        {
                            Method = HttpMethod.Get,
                            Url = $"{api.Url}osfinstalledbase/v3/{s}?id={id}&originator=easyportal&correlationId=123456",
                            Headers = new Dictionary<string, string>() {
                            { "Authorization", $"Bearer {a.Value.Token.Token}" },
                            { "x-api-key", api.ApiKeyIB }
                        },
                            ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded
                        });

                        r.Results.Add(new CheckResultEnv()
                        {
                            Url = res.Request.Url,
                            Result = res.Raw,
                            ApiKey = api.ApiKeyIB,
                            Status = res.StatusCode.ToString(),
                            Data = res
                        });

                        if (res.StatusCode == System.Net.HttpStatusCode.OK)
                            break;
                    }

                    foreach (var s in searchApiSC)
                    {
                        res = NetHelper.Run(new NetRequest()
                        {
                            Method = HttpMethod.Get,
                            Url = $"{api.Url}osfcustomersearch/v3/{s}?originator=easyportal&correlationId=1233321123321&id={id}",
                            Headers = new Dictionary<string, string>() {
                            { "Authorization", $"Bearer {a.Value.Token.Token}" },
                            { "x-api-key", api.ApiKeySC }
                        },
                            ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded
                        });

                        r.Results.Add(new CheckResultEnv()
                        {
                            Url = res.Request.Url,
                            ApiKey = api.ApiKeySC,
                            Result = res.Raw,
                            Status = res.StatusCode.ToString(),
                            Data = res
                        });

                        if (res.StatusCode == System.Net.HttpStatusCode.OK)
                            break;
                    }
                }

                results.Add(r);
            }

            return Ok(results);
        }

        private async Task<ResponseCacheModel> GetToken(RemoteAuth env, List<CheckResult> results)
        {
            CheckResult r = new CheckResult()
            {
                Id = "auth",
                Results = new List<CheckResultEnv>()
            };

            bool isfirst = results.Count == 0;

            if (!isfirst)
                r = results[0];

            var res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Post,
                Url = env.Url,
                Headers = new Dictionary<string, string>() {
                    { "authorization", env.Auth }
                },
                ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded,
                Data = $"grant_type=client_credentials&client_id={env.ClientId}"
            });

            r.Results.Add(new CheckResultEnv() { Data = res });

            if (res.Response == default)
            {
                return default;
            }

            env.Token = JsonConvert.DeserializeObject<ResponseCacheModel>(res.Raw);

            if(isfirst)
                results.Add(r);

            return env.Token;
        }
    }

    public class CheckResult
    { 
        public string Id { get; set; }

        public List<CheckResultEnv> Results { get; set; }
    }

    public class CheckResultEnv : ApiConfig
    { 
        public string Result { get; set; }

        public string ApiKey { get; set; }

        public string Status { get; set; }

        public NetResult Data { get; set; }
    }

    public class RemoteApi : ApiConfig
    { 
        public string ApiKeyIB { get; set; }

        public string ApiKeySC { get; set; }
    }

    public class RemoteAuth : ApiConfig
    {
        public string ClientId { get; set; }

        public string Auth { get; set; }

        public ResponseCacheModel Token { get; set; }
    }

    public class ApiConfig
    {
        public string Url { get; set; }
    }
}
