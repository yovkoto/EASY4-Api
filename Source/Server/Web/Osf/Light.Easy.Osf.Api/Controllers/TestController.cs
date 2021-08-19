namespace Light.Easy.Osf.Api.Controllers
{
    using Light.Easy.Domain.Common;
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
    using System;

    [Route("[controller]")]
    public class TestController : EasyBaseController
    {
        public enum Environments
        {
            test = 1,
            dev = 2,
            preprod = 3,
            prod = 4
        }
        private readonly ISessionService sessionService;

        private Dictionary<Environments, RemoteAuth> auth = new Dictionary<Environments, RemoteAuth>();

        private Dictionary<Environments, RemoteApi> api = new Dictionary<Environments, RemoteApi>();


        public TestController(ISessionService sessionService)
        {
            this.sessionService = sessionService;

            this.auth.Add(Environments.test, new RemoteAuth()
            {
                Url = "https://dxl-test.auth.eu-central-1.amazoncognito.com/oauth2/token",
                ClientId = "2u9l40tk1qgs2i0d1e1bba7ctu",
                Auth = "Basic MnU5bDQwdGsxcWdzMmkwZDFlMWJiYTdjdHU6MXZpNjhlaGFtZ2F1bjVuYjZ0MWk5OGltMDBza21zbjQyODhzOGRhdmh2a21kYWdrMTB0aQ=="
            });

            this.auth.Add(Environments.dev, new RemoteAuth()
            {
                Url = "https://dxl-dev.auth.eu-central-1.amazoncognito.com/oauth2/token",
                ClientId = "5ds3qn7d0p7qm94oemgs3u92op",
                Auth = "Basic NWRzM3FuN2QwcDdxbTk0b2VtZ3MzdTkyb3A6M2phZmNhYjk1dnZrZWI3YWs1MThqdTY3NXRnZGYyYnN0YmxuNTlvMDNlaHJpaW5zOGZv"
            });

            this.auth.Add(Environments.preprod, new RemoteAuth()
            {
                Url = "https://dxl-preprod.auth.eu-central-1.amazoncognito.com/oauth2/token",
                ClientId = "5coq7q7ugrpu0cp1c4i43a4hh",
                Auth = "Basic NWNvcTdxN3VncnB1MGNwMWM0aTQzYTRoaDpwNmF0c25yczF2c250cHA5NjRybjhlb3V1ZG02Ym1tb3A2Nmo5ZjkwZjBycW52bTg1dDY="
            });

            this.auth.Add(Environments.prod, new RemoteAuth()
            {
                Url = "https://dxl-prod.auth.eu-central-1.amazoncognito.com/oauth2/token",
                ClientId = "65k6fejq4i3nimidt136up2muh",
                Auth = "Basic NjVrNmZlanE0aTNuaW1pZHQxMzZ1cDJtdWg6b29xaTZmbzQxOGtlNjd1bGppc2lkYTRvanE2cnVvNmM1M2EzZm1wNmFwaDA4anBiYzNi"
            });

            this.api.Add(Environments.test, new RemoteApi()
            {
                Url = "https://proxy.tradelight.net:443/dxl/test/", //"https://devproxy-int-osf.tradelight.net/",
                ApiKeyIB = "jceyWANN0Rltj3IS6REeBF5pngKbCMbb",
                ApiKeySC = "LXVi5rutkatPaR87wYjaYRf0kF9ey0qc"
            });

            this.api.Add(Environments.dev, new RemoteApi()
            {
                Url = "https://proxy.tradelight.net:443/dxl/dev/", //"https://devproxy-dev-osf.tradelight.net/",
                ApiKeyIB = "6qzLskMfWggMh6V6yXa3seGCpOhWQKP2",
                ApiKeySC = "fVJcmCUtTDI4B5jsR2Rz1dE9vj6ISWML"
            });

            this.api.Add(Environments.preprod, new RemoteApi()
            {
                Url = "https://proxy.tradelight.net:443/dxl/preprod/", //https://devproxy-preprod-osf.tradelight.net/",
                ApiKeyIB = "51mjQDjnpYXqo5tZ6mPUTXP20HxWzVf8",
                ApiKeySC = "FfufPAtnhzZxfPdE1UVJaS7T6USXJjrB"
            });

            this.api.Add(Environments.prod, new RemoteApi()
            {
                Url = "https://proxy.vf-easy.de:443/dxl/prod/",
                ApiKeyIB = "7KAmXAA8bSrBYhXFUuFMWdbZU3boeXP7",
                ApiKeySC = "1otYx0iHf7GCon0l9ZCMI2S2EhZLv1KV"
            });
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> Check(string values, string originator = "easyportal")
        {
            List<string> ids = values.Split(';').ToList();

            List<CheckResult> results = new List<CheckResult>();

            foreach (var a in this.auth)
            {
                this.GetToken(a.Value);
            }

            NetResult res = null;
            List<string> urls = new List<string>();

            foreach (var id in ids)
            {
                CheckResult r = new CheckResult()
                {
                    Id = id,
                    Results = new List<CheckResultEnv>()
                };

                foreach (var a in this.auth)
                {
                    var api = this.api[a.Key];

                    urls = "search/installedbase;legacy/search/installedbase;installedbase".Split(';').ToList();

                    foreach (var url in urls)
                    {
                        res = NetHelper.Run(new NetRequest()
                        {
                            Method = HttpMethod.Get,
                            Url = $"{api.Url}osfinstalledbase/v3/{url}?id={id}&originator={originator}&correlationId=123456",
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
                            Status = res.StatusCode.ToString()
                        });
                    }

                    urls = "search;search/legacy;search/legacy/mobile;search/legacy/cable;search/legacy/fixed".Split(';').ToList();

                    foreach (var url in urls)
                    {
                        res = NetHelper.Run(new NetRequest()
                        {
                            Method = HttpMethod.Get,
                            Url = $"{api.Url}osfcustomersearch/v3/{url}?originator={originator}&correlationId=1233321123321&id={id}",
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
                            Status = res.StatusCode.ToString()
                        });
                    }
                }

                results.Add(r);
            }

            return Ok(results);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> CheckSingle([FromQuery] CheckModel model)
        {
            var id = model.Value;
            var env = (Environments)Enum.Parse(typeof(Environments), model.Env);
            var a = this.auth[env];
            this.GetToken(a);

            CheckResult result = new CheckResult()
            {
                Id = id,
                Results = new List<CheckResultEnv>()
            };

            var api = this.api[env];
            var url = model.Path;
            var endpoint = $"osf{model.Endpoint.ToLower()}";
            var originator = model.Originator;
            var correlationId = model.CorrelationId;

            var res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Get,
                Url = $"{api.Url}{endpoint}/v3/{url}?id={id}&originator={originator}&correlationId={correlationId}",

                Headers = new Dictionary<string, string>() {
                { "Authorization", $"Bearer {a.Token.Token}" },
                { "x-api-key", api.ApiKeyIB }
                },
                ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded
            });

            result.Results.Add(new CheckResultEnv()
            {
                Url = res.Request.Url,
                Result = res.Raw,
                ApiKey = api.ApiKeyIB,
                Status = res.StatusCode.ToString()
            });

            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> CheckWithEnv(string values,
            string originator = "easyportal",
            Environments env = Environments.dev)
        {
            List<string> ids = values.Split(';').ToList();

            List<CheckResult> results = new List<CheckResult>();

            var a = this.auth[env];
            this.GetToken(a);

            NetResult res = null;
            List<string> urls = new List<string>();

            foreach (var id in ids)
            {
                CheckResult r = new CheckResult()
                {
                    Id = id,
                    Results = new List<CheckResultEnv>()
                };

                var api = this.api[env];

                urls = "search/installedbase;legacy/search/installedbase;installedbase".Split(';').ToList();

                foreach (var url in urls)
                {
                    res = NetHelper.Run(new NetRequest()
                    {
                        Method = HttpMethod.Get,
                        Url = $"{api.Url}osfinstalledbase/v3/{url}?id={id}&originator={originator}&correlationId=123456",
                        Headers = new Dictionary<string, string>() {
                        { "Authorization", $"Bearer {a.Token.Token}" },
                        { "x-api-key", api.ApiKeyIB }
                    },
                        ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded
                    });

                    r.Results.Add(new CheckResultEnv()
                    {
                        Url = res.Request.Url,
                        Result = res.Raw,
                        ApiKey = api.ApiKeyIB,
                        Status = res.StatusCode.ToString()
                    });
                }

                urls = "search;search/legacy;search/legacy/mobile;search/legacy/cable;search/legacy/fixed".Split(';').ToList();

                foreach (var url in urls)
                {
                    res = NetHelper.Run(new NetRequest()
                    {
                        Method = HttpMethod.Get,
                        Url = $"{api.Url}osfcustomersearch/v3/{url}?originator={originator}&correlationId=1233321123321&id={id}",
                        Headers = new Dictionary<string, string>() {
                        { "Authorization", $"Bearer {a.Token.Token}" },
                        { "x-api-key", api.ApiKeySC }
                    },
                        ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded
                    });

                    r.Results.Add(new CheckResultEnv()
                    {
                        Url = res.Request.Url,
                        ApiKey = api.ApiKeySC,
                        Result = res.Raw,
                        Status = res.StatusCode.ToString()
                    });
                }
                results.Add(r);
            }

            return Ok(results);
        }

        private ResponseCacheModel GetToken(RemoteAuth env)
        {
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

            if (res.Response == default)
            {
                return default;
            }

            env.Token = JsonConvert.DeserializeObject<ResponseCacheModel>(res.Raw);

            return env.Token;
        }
    }

    public class CheckModel
    {
        // e.g. customersearch or installedbase
        public string Endpoint { get; set; }

        // remote path e.g. search/legacy/mobile
        public string Path { get; set; } = "";

        // prod, preprod, dev or test
        public string Env { get; set; }

        // id to be checked
        public string Value { get; set; }

        public string Originator { get; set; } = "easyportal";

        public string CorrelationId { get; set; }

        //search/installedbase;legacy/search/installedbase;installedbase
        //search;search/legacy;search/legacy/mobile;search/legacy/cable;search/legacy/fixed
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
