namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Reflection;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.BundleModels;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using Light.Easy.Osf.Domain.PcatEx;
    using Light.Easy.Osf.Domain.SessionModels;
    using Light.Easy.Osf.Domain.Settings;
    using Light.Easy.Web.Log.Abstractions;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    [Route("[controller]")]
    public class TestController : EasyBaseController
    {
        private readonly ISessionService sessionService;
        private readonly IConfiguration configuration;

        private readonly IOsfCustomerService customerService;
        private readonly IPcatExService pcatService;

        private Dictionary<Environments, RemoteAuth> auth = new Dictionary<Environments, RemoteAuth>();

        private Dictionary<Tuple<Environments, EndPoints>, RemoteApi> api = new Dictionary<Tuple<Environments, EndPoints>, RemoteApi>();

        public TestController(
            ISessionService sessionService,
            IConfiguration configuration,
            IOsfCustomerService customerService,
            IPcatExService pcatService)
        {
            this.customerService = customerService;
            this.sessionService = sessionService;
            this.configuration = configuration;
            this.pcatService = pcatService;

            var fName = "Ntest.json";
            var path = System.IO.Path.Combine(Environment.CurrentDirectory, $"./Data/{fName}");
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
                this.auth.Add(Environments.Prod, new RemoteAuth()
                {
                    Url = obj.Session.Url,
                    ClientId = obj.Session.Data.ToString().Split('&')[1].Split("=")[1],
                    Auth = obj.Session.Headers["Authorization"]
                });

                this.api.Add(Tuple.Create(Environments.Prod, EndPoints.CustomerSearch), new RemoteApi()
                {
                    Url = obj.CustomerSearch.Url,
                    ApiKey = obj.CustomerSearch.Headers["x-api-key"]
                });

                this.api.Add(Tuple.Create(Environments.Prod, EndPoints.InstalledBase), new RemoteApi()
                {
                    Url = obj.InstalledBase.Url,
                    ApiKey = obj.InstalledBase.Headers["x-api-key"]
                });

                this.api.Add(Tuple.Create(Environments.Prod, EndPoints.PcatExport), new RemoteApi()
                {
                    Url = obj.PcatExport.Url,
                    ApiKey = obj.PcatExport.Headers["x-api-key"]
                });
            }

            results = jsonX["Osf"]["Test"]?["OsfSettings"];
            if (results != null)
            {
                var obj = results.ToObject<OsfSettings>();
                this.auth.Add(Environments.Test, new RemoteAuth()
                {
                    Url = obj.Session.Url,
                    ClientId = obj.Session.Data.ToString().Split('&')[1].Split("=")[1],
                    Auth = obj.Session.Headers["Authorization"]
                });

                this.api.Add(Tuple.Create(Environments.Test, EndPoints.CustomerSearch), new RemoteApi()
                {
                    Url = obj.CustomerSearch.Url,
                    ApiKey = obj.CustomerSearch.Headers["x-api-key"]
                });

                this.api.Add(Tuple.Create(Environments.Test, EndPoints.InstalledBase), new RemoteApi()
                {
                    Url = obj.InstalledBase.Url,
                    ApiKey = obj.InstalledBase.Headers["x-api-key"]
                });

                this.api.Add(Tuple.Create(Environments.Test, EndPoints.PcatExport), new RemoteApi()
                {
                    Url = obj.PcatExport.Url,
                    ApiKey = obj.PcatExport.Headers["x-api-key"]
                });
            }

            results = jsonX["Osf"]["Development"]?["OsfSettings"];
            if (results != null)
            {
                var obj = results.ToObject<OsfSettings>();
                this.auth.Add(Environments.Dev, new RemoteAuth()
                {
                    Url = obj.Session.Url,
                    ClientId = obj.Session.Data.ToString().Split('&')[1].Split("=")[1],
                    Auth = obj.Session.Headers["Authorization"]
                });

                this.api.Add(Tuple.Create(Environments.Dev, EndPoints.CustomerSearch), new RemoteApi()
                {
                    Url = obj.CustomerSearch.Url,
                    ApiKey = obj.CustomerSearch.Headers["x-api-key"]
                });

                this.api.Add(Tuple.Create(Environments.Dev, EndPoints.InstalledBase), new RemoteApi()
                {
                    Url = obj.InstalledBase.Url,
                    ApiKey = obj.InstalledBase.Headers["x-api-key"]
                });

                this.api.Add(Tuple.Create(Environments.Dev, EndPoints.PcatExport), new RemoteApi()
                {
                    Url = obj.PcatExport.Url,
                    ApiKey = obj.PcatExport.Headers["x-api-key"]
                });
            }

            results = jsonX["Osf"]["PreProd"]?["OsfSettings"];
            if (results != null)
            {
                var obj = results.ToObject<OsfSettings>();
                this.auth.Add(Environments.PreProd, new RemoteAuth()
                {
                    Url = obj.Session.Url,
                    ClientId = obj.Session.Data.ToString().Split('&')[1].Split("=")[1],
                    Auth = obj.Session.Headers["Authorization"]
                });

                this.api.Add(Tuple.Create(Environments.PreProd, EndPoints.CustomerSearch), new RemoteApi()
                {
                    Url = obj.CustomerSearch.Url,
                    ApiKey = obj.CustomerSearch.Headers["x-api-key"]
                });

                this.api.Add(Tuple.Create(Environments.PreProd, EndPoints.InstalledBase), new RemoteApi()
                {
                    Url = obj.InstalledBase.Url,
                    ApiKey = obj.InstalledBase.Headers["x-api-key"]
                });

                this.api.Add(Tuple.Create(Environments.PreProd, EndPoints.PcatExport), new RemoteApi()
                {
                    Url = obj.PcatExport.Url,
                    ApiKey = obj.PcatExport.Headers["x-api-key"]
                });
            }
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> CheckSingle([FromQuery] CheckModel model, [FromBody] dynamic postModel)
        {
            CheckResult result = new CheckResult()
            {
                Results = new List<CheckResultEnv>()
            };

            var env = model.Env;
            var a = this.auth[env];
            this.GetToken(a);

            var endpoint = model.Endpoint;
            var api = this.api[Tuple.Create(env, endpoint)];
            var url = model.Path;
            var originator = model.Originator;
            var correlationId = model.CorrelationId;
            var query = string.Empty;
            var jsonPostModel = JsonConvert.SerializeObject(postModel);

            if (!string.IsNullOrEmpty(model.Value)) // for header params model
            {
                var fields = model.Value.Split(';');
                var fd = new Dictionary<string, string>();
                foreach (var f in fields)
                {
                    var arr = f.Split(":");
                    fd.Add(arr[0], arr[1]); // .ToLowerInvariant().Trim()
                }

                dynamic obj = url switch
                {
                    "search" => new CustomerRequestModel(),
                    "search/legacy" => new CustomerLegacyRequestModel(),
                    "search/legacy/mobile" => new CustomerLegacyMobileRequestModel(),
                    "search/legacy/fixed" => new CustomerLegacyFixedRequestModel(),
                    "search/legacy/cable" => new CustomerLegacyCableRequestModel(),

                    "search/installedbase" => new InstalledBaseSearchRequestModel(),
                    "legacy/mobile/search/installedbase" => new InstalledBaseSearchRequestModel(),
                    "legacy/search/installedbase" => new InstalledBaseSearchRequestModel(),
                    "installedbase" => new InstalledBaseRequestModel(),

                    "bundle/eligibility" => new InstalledBaseRequestModel(),
                    "bundle/eligibility/gigakombi" => new InstalledBaseRequestModel(),
                    "bundle/eligibility/gigakombitv" => new InstalledBaseRequestModel(),
                    "bundle/eligibility/gigacube" => new InstalledBaseRequestModel(),

                    "version" => new PcatExVersionRequestModel(),
                    "version/mobile" => new PcatExVersionRequestModel(),
                    "version/cable" => new PcatExVersionRequestModel(),
                    "version/fixed" => new PcatExVersionRequestModel(),
                    "catalog" => new PcatExCatalogResponseModel(),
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

            dynamic postObj = url switch
            {
                "bundle/eligibility" =>
                    JsonConvert.DeserializeObject<BundleEligibilityRequestModel>(jsonPostModel),
                "bundle/eligibility/gigakombi" =>
                    JsonConvert.DeserializeObject<BundleEligibilityRequestModel>(jsonPostModel),
                "bundle/eligibility/gigakombitv" =>
                JsonConvert.DeserializeObject<BundleEligibilityRequestModel>(jsonPostModel),
                "bundle/eligibility/gigacube" =>
                JsonConvert.DeserializeObject<BundleEligibilityRequestModel>(jsonPostModel),
                _ => throw new Exception($"there is not such a body requestModel: {nameof(postModel)}")
            };

            var res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Post,
                Url = $"{api.Url}/{url}?{query}originator={originator}&correlationId={correlationId}",
                Headers = new Dictionary<string, string>()
                {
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

            return this.Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> CheckSingle([FromQuery] CheckModel model)
        {
            CheckResult result = new CheckResult()
            {
                Results = new List<CheckResultEnv>()
            };

            var env = model.Env;
            var a = this.auth[env];
            this.GetToken(a);

            var endpoint = model.Endpoint;
            var api = this.api[Tuple.Create(env, endpoint)];
            var url = model.Path;
            var originator = model.Originator;
            var correlationId = model.CorrelationId;
            var query = string.Empty;

            if (!string.IsNullOrEmpty(model.Value)) // for header params model
            {
                var fields = model.Value.Split(';');
                var fd = new Dictionary<string, string>();
                foreach (var f in fields)
                {
                    var arr = f.Split(":");
                    fd.Add(arr[0], arr[1]); // .ToLowerInvariant().Trim()
                }

                dynamic obj = url switch
                {
                    "search" => new CustomerRequestModel(),
                    "search/legacy" => new CustomerLegacyRequestModel(),
                    "search/legacy/mobile" => new CustomerLegacyMobileRequestModel(),
                    "search/legacy/fixed" => new CustomerLegacyFixedRequestModel(),
                    "search/legacy/cable" => new CustomerLegacyCableRequestModel(),

                    "search/installedbase" => new InstalledBaseSearchRequestModel(),
                    "legacy/mobile/search/installedbase" => new InstalledBaseSearchRequestModel(),
                    "legacy/search/installedbase" => new InstalledBaseSearchRequestModel(),
                    "installedbase" => new InstalledBaseRequestModel(),

                    "version" => new PcatExVersionRequestModel(),
                    "version/mobile" => new PcatExVersionRequestModel(),
                    "version/cable" => new PcatExVersionRequestModel(),
                    "version/fixed" => new PcatExVersionRequestModel(),
                    "catalog" => new PcatExVersionRequestModel(),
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

            var res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Get,
                Url = $"{api.Url}/{url}?{query}originator={originator}&correlationId={correlationId}",
                Headers = new Dictionary<string, string>()
                {
                { "Authorization", $"Bearer {a.Token.Token}" },
                { "x-api-key", api.ApiKey }
                },
            });

            result.Results.Add(new CheckResultEnv()
            {
                Url = res.Request.Url,
                Result = res.Raw,
                ApiKey = api.ApiKey,
                Status = res.StatusCode.ToString()
            });

            return this.Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("[action]")]
        public async Task<IActionResult> CheckPcatProccess()
        {
            await this.pcatService.Process(new PcatExVersionRequestModel());

            return this.Ok();
        }
        // [HttpGet("[action]")]
        // public string Configuration()
        // {
        //    var root = (IConfigurationRoot)this.configuration;
        //    var debugView = root.GetDebugView();
        //    return debugView; // new JsonResult(this.configuration.AsEnumerable().ToList());
        // }

        // [HttpPost("[action]")]
        // public async Task<IActionResult> nba([FromQuery] CheckModel model, [FromBody] dynamic postModel)
        // {

        // string contextDealerVoidValue = "99999999";
        //    return Ok(await this.customerService.LoadTariffTips("vf", new Domain.Customer.CustomerResultModel(), contextDealerVoidValue));

        // }
        private ResponseCacheModel GetToken(RemoteAuth env)
        {
            var res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Post,
                Url = env.Url,
                Headers = new Dictionary<string, string>()
                {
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

    public enum Environments
    {
        Dev,
        Test,
        PreProd,
        Prod
    }

    public enum EndPoints
    {
        CustomerSearch,
        InstalledBase,
        PcatExport
    }

    public class CheckModel
    {
        // e.g. customersearch or installedbase
        public EndPoints Endpoint { get; set; }

        // remote path e.g. search/legacy/mobile
        public string Path { get; set; } = string.Empty;

        // prod, preprod, dev or test
        public Environments Env { get; set; }

        // public string Target { get; set; }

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
