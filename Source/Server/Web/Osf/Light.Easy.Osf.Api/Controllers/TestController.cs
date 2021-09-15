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
    using System.IO;
    using Newtonsoft.Json.Linq;
    using Light.Easy.Osf.Domain.Settings;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using System.Reflection;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using Light.Easy.Osf.Domain.BundleModels;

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
        public enum EndPoints
        {
            CustomerSearch = 1,
            InstalledBase = 2,
        }

        private readonly ISessionService sessionService;

        private Dictionary<Environments, RemoteAuth> auth = new Dictionary<Environments, RemoteAuth>();

        private Dictionary<Tuple<Environments, EndPoints>, RemoteApi> api = new Dictionary<Tuple<Environments, EndPoints>, RemoteApi>();

        public TestController(ISessionService sessionService)
        {
            this.sessionService = sessionService;

            //var fName = "appsettings.Shared.json";
            var fName = "Ntest.json";
            var path = System.IO.Path.Combine(Environment.CurrentDirectory, $"./shared/{fName}");
            if (!System.IO.File.Exists(path))
            {
                throw new Exception($"File Not found {fName}");
            }

            using StreamReader r = new StreamReader(path);
            string json = r.ReadToEnd();
            JObject jsonX = JObject.Parse(json);

            var results = jsonX["Osf"]["Production"]?["OsfSettings"];
            if (results != null)
            {
                var obj = results.ToObject<OsfSettings>();
                this.auth.Add(Environments.prod, new RemoteAuth()
                {
                    Url = obj.Session.Url,
                    ClientId = obj.Session.Data.ToString().Split('&')[1].Split("=")[1],
                    Auth = obj.Session.Headers["Authorization"]
                });

                this.api.Add(Tuple.Create(Environments.prod, EndPoints.CustomerSearch), new RemoteApi()
                {
                    Url = obj.CustomerSearch.Url,
                    ApiKey = obj.CustomerSearch.Headers["x-api-key"]
                });

                this.api.Add(Tuple.Create(Environments.prod, EndPoints.InstalledBase), new RemoteApi()
                {
                    Url = obj.InstalledBase.Url,
                    ApiKey = obj.InstalledBase.Headers["x-api-key"]
                });
            }

            results = jsonX["Osf"]["Test"]?["OsfSettings"];
            if (results != null)
            {
                var obj = results.ToObject<OsfSettings>();
                this.auth.Add(Environments.test, new RemoteAuth()
                {
                    Url = obj.Session.Url,
                    ClientId = obj.Session.Data.ToString().Split('&')[1].Split("=")[1],
                    Auth = obj.Session.Headers["Authorization"]
                });

                this.api.Add(Tuple.Create(Environments.test, EndPoints.CustomerSearch), new RemoteApi()
                {
                    Url = obj.CustomerSearch.Url,
                    ApiKey = obj.CustomerSearch.Headers["x-api-key"]
                });

                this.api.Add(Tuple.Create(Environments.test, EndPoints.InstalledBase), new RemoteApi()
                {
                    Url = obj.InstalledBase.Url,
                    ApiKey = obj.InstalledBase.Headers["x-api-key"]
                });
            }

            results = jsonX["Osf"]["Development"]?["OsfSettings"];
            if (results != null)
            {
                var obj = results.ToObject<OsfSettings>();
                this.auth.Add(Environments.dev, new RemoteAuth()
                {
                    Url = obj.Session.Url,
                    ClientId = obj.Session.Data.ToString().Split('&')[1].Split("=")[1],
                    Auth = obj.Session.Headers["Authorization"]
                });

                this.api.Add(Tuple.Create(Environments.dev, EndPoints.CustomerSearch), new RemoteApi()
                {
                    Url = obj.CustomerSearch.Url,
                    ApiKey = obj.CustomerSearch.Headers["x-api-key"]
                });

                this.api.Add(Tuple.Create(Environments.dev, EndPoints.InstalledBase), new RemoteApi()
                {
                    Url = obj.InstalledBase.Url,
                    ApiKey = obj.InstalledBase.Headers["x-api-key"]
                });
            }

            results = jsonX["Osf"]["PreProd"]?["OsfSettings"];
            if (results != null)
            {
                var obj = results.ToObject<OsfSettings>();
                this.auth.Add(Environments.preprod, new RemoteAuth()
                {
                    Url = obj.Session.Url,
                    ClientId = obj.Session.Data.ToString().Split('&')[1].Split("=")[1],
                    Auth = obj.Session.Headers["Authorization"]
                });

                this.api.Add(Tuple.Create(Environments.preprod, EndPoints.CustomerSearch), new RemoteApi()
                {
                    Url = obj.CustomerSearch.Url,
                    ApiKey = obj.CustomerSearch.Headers["x-api-key"]
                });

                this.api.Add(Tuple.Create(Environments.preprod, EndPoints.InstalledBase), new RemoteApi()
                {
                    Url = obj.InstalledBase.Url,
                    ApiKey = obj.InstalledBase.Headers["x-api-key"]
                });
            }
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
                    var api = this.api[Tuple.Create(a.Key, EndPoints.InstalledBase)];
                    urls = "search/installedbase;legacy/search/installedbase;installedbase".Split(';').ToList();

                    foreach (var url in urls)
                    {
                        res = NetHelper.Run(new NetRequest()
                        {
                            Method = HttpMethod.Get,
                            Url = $"{api.Url}/{url}?id={id}&originator={originator}&correlationId=123456",
                            Headers = new Dictionary<string, string>() {
                            { "Authorization", $"Bearer {a.Value.Token.Token}" },
                            { "x-api-key", api.ApiKey }
                        },
                            ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded
                        });

                        r.Results.Add(new CheckResultEnv()
                        {
                            Url = res.Request.Url,
                            Result = res.Raw,
                            ApiKey = api.ApiKey,
                            Status = res.StatusCode.ToString()
                        });
                    }


                    api = this.api[Tuple.Create(a.Key, EndPoints.CustomerSearch)];
                    urls = "search;search/legacy;search/legacy/mobile;search/legacy/cable;search/legacy/fixed".Split(';').ToList();

                    foreach (var url in urls)
                    {
                        res = NetHelper.Run(new NetRequest()
                        {
                            Method = HttpMethod.Get,
                            Url = $"{api.Url}/{url}?id={id}&originator={originator}&correlationId=1233321123321",
                            Headers = new Dictionary<string, string>() {
                            { "Authorization", $"Bearer {a.Value.Token.Token}" },
                            { "x-api-key", api.ApiKey }
                        },
                            ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded
                        });

                        r.Results.Add(new CheckResultEnv()
                        {
                            Url = res.Request.Url,
                            ApiKey = api.ApiKey,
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
        public async Task<IActionResult> CheckSingle([FromQuery] CheckModel model, [FromBody] dynamic postModel)
        {
            CheckResult result = new CheckResult()
            {
                Results = new List<CheckResultEnv>()
            };

            var env = (Environments)Enum.Parse(typeof(Environments), model.Env);
            var a = this.auth[env];
            this.GetToken(a);

            var endpoint = (EndPoints)Enum.Parse(typeof(EndPoints), model.Endpoint);
            var api = this.api[Tuple.Create(env, endpoint)];
            var url = model.Path;
            var originator = model.Originator;
            var correlationId = model.CorrelationId;
            var query = string.Empty;
            var jsonPostModel = JsonConvert.SerializeObject(postModel);

            if (!String.IsNullOrEmpty(model.Value))  //for header params model
            {
                var fields = model.Value.Split(';');
                var fd = new Dictionary<string, string>();
                foreach (var f in fields)
                {
                    var arr = f.Split(":");
                    fd.Add(arr[0], arr[1]);//.ToLowerInvariant().Trim()
                }

                dynamic obj = url switch
                {
                    ("search") => new CustomerRequestModel(),
                    ("search/legacy") => new CustomerLegacyRequestModel(),
                    ("search/legacy/mobile") => new CustomerLegacyMobileRequestModel(),
                    ("search/legacy/fixed") => new CustomerLegacyFixedRequestModel(),
                    ("search/legacy/cable") => new CustomerLegacyCableRequestModel(),

                    ("search/installedbase") => new InstalledBaseSearchRequestModel(),
                    ("legacy/mobile/search/installedbase") => new InstalledBaseSearchRequestModel(),
                    ("legacy/search/installedbase") => new InstalledBaseSearchRequestModel(),
                    ("installedbase") => new InstalledBaseRequestModel(),
                    _ => throw new Exception($"Not expected direction value: {url}"),
                };

                foreach (PropertyInfo propertyInfo in obj.GetType().GetProperties())
                {
                    var propertyName = propertyInfo.Name;
                    if (fd.Any(x => x.Key == propertyName))
                    {
                        query += $"{propertyName}={fd[propertyName]}&";
                    }
                }
            }

            dynamic postObj = null;
            if (!string.IsNullOrEmpty(postModel.ToString()))// for Post body model
            {
                postObj = url switch
                {
                    ("bundle/eligibility") =>
                        JsonConvert.DeserializeObject<BundleEligibilityRequestModel>(jsonPostModel),
                    ("bundle/eligibility/gigakombi") =>
                        JsonConvert.DeserializeObject<BundleEligibilityRequestModel>(jsonPostModel),
                    ("bundle/eligibility/gigakombitv") =>
                   JsonConvert.DeserializeObject<BundleEligibilityRequestModel>(jsonPostModel),
                    ("bundle/eligibility/gigacube") =>
                    JsonConvert.DeserializeObject<BundleEligibilityRequestModel>(jsonPostModel),
                    _ => throw new Exception($"there is not such a body requestModel: {nameof(postModel)}")
                };
            }

            var res = NetHelper.Run(new NetRequest()
            {
                Method = (string.IsNullOrEmpty(postModel.ToString()) ? HttpMethod.Get : HttpMethod.Post),
                Url = $"{api.Url}/{url}?{query}originator={originator}&correlationId={correlationId}",
                Headers = new Dictionary<string, string>() {
                { "Authorization", $"Bearer {a.Token.Token}" },
                { "x-api-key", api.ApiKey }
                },
                Data = postObj
            });

            result.Results.Add(new CheckResultEnv()
            {
                Url = res.Request.Url,
                Result = res.Raw,
                ApiKey = api.ApiKey,
                Status = res.StatusCode.ToString()
            });

            return Ok(result);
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

        public string Data { get; set; }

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
        public string ApiKey { get; set; }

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
