namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;

    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Utils;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Caching.Distributed;
    using Newtonsoft.Json;

    [ApiController]
    [Route("api/[controller]")]
    public class SessionController : ControllerBase
    {
        private readonly IDistributedCache cache;

        public SessionController(IDistributedCache cache)
        {
            this.cache = cache;
        }

        [HttpPost(nameof(FindSession))]
        public async Task<object> FindSession([FromBody] RequestObj input)
        {
            var value = await this.cache.GetStringAsync(input.Id);

            if (value == null)
            {
                value = await this.SetSession(input);
            }

            return value;
        }

        [HttpPost(nameof(SetSession))]
        public async Task<string> SetSession([FromBody] RequestObj input)
        {
            var res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Post,
                Url = "https://dxl-test.auth.eu-central-1.amazoncognito.com/oauth2/token",
                Headers = new Dictionary<string, string>()
                {
                    { "authorization", "Basic MnU5bDQwdGsxcWdzMmkwZDFlMWJiYTdjdHU6MXZpNjhlaGFtZ2F1bjVuYjZ0MWk5OGltMDBza21zbjQyODhzOGRhdmh2a21kYWdrMTB0aQ==" }, // TODO
                },
                ContentType = Constants.HttpContentType.ApplicationFormUrlEncoded,
                Data = "grant_type=client_credentials&client_id=2u9l40tk1qgs2i0d1e1bba7ctu", // TODO
            });

            if (res.Response == default)
            {
                return "Nope.";
            }

            var responseObj = JsonConvert.DeserializeObject<ResponseObj>(res.Raw);

            await this.cache.SetStringAsync(input.Id, responseObj.Token, new DistributedCacheEntryOptions()
            {
                AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(3),
                //AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(t.Expires),
            });

            return responseObj.Token;
        }
    }

    public class ResponseObj
    {
        [JsonProperty("expires_in")]
        public int Expires { get; set; }

        [JsonProperty("access_token")]
        public string Token { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }
    }

    public class RequestObj
    {
        public string Id { get; set; }
    }
}
