namespace Light.Easy.Web.Otelo.Domain.Model
{
    using System;
    using System.Linq;
    using System.Net.Http;
    using System.Security.Principal;
    using System.Threading.Tasks;
    using System.Web;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.Domain;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Configuration;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;
    using static Light.Easy.Web.Otelo.Domain.Model.AuthTokenRequest;


    public class AuthTokenRepository : ICacheable
    {
        EasyPrincipal principal;
        CustomerLogin customer;
        readonly ICache cache;
        readonly IBrandApiService brandApiService;

        public AuthTokenRepository(IBrandApiService brandApiService,
            ICache cache)
        {
            this.brandApiService = brandApiService;
            this.cache = cache;
        }

        public async Task<AuthToken> Get(OperationContext context)
        {
            this.principal = (EasyPrincipal)context.principal;

            this.customer = context.model as CustomerLogin;

            var token = await this.cache.GetObjecAsynct<AuthToken>(this);

            if (token == null || !token.isValid)
            {
                var res = this.brandApiService.Run<AuthTokenResponse, TokenData>(this.GetRequest(context));

                token = new AuthToken() { token = res.data, lastUsage = DateTime.Now };
            }
            else
            {
                token.lastUsage = DateTime.Now;
            }

            await this.cache.SetObjectAsync(this.Key, token, Defaults.DefaultCacheLifetime);

            return token;
        }

        //public async Task<AuthToken> Get(IPrincipal principal,
        //    CustomerLogin customer)
        //{
        //    this.principal = (EasyPrincipal)principal;
        //    this.customer = customer;

        //    var token = await this.cache.GetObject<AuthToken>(this);

        //    if (token == null)
        //    {
        //        var res = this.brandApiService.Run<AuthTokenResponse, TokenData>(this.GetRequest(customer));
        //        token = new AuthToken() { token = res.data };
        //        await this.cache.SetObject(this.Key, token);
        //    }

        //    return token;
        //}

        AuthTokenRequest GetRequest(OperationContext context)
        {
            AuthTokenRequest r = new AuthTokenRequest() { operation = context };

            EasyConnection config = ContainerContext.Current.Configuration.Local.Interfaces.Where(x => x.Id == InterfaceKeys.ApiBrand).First();

            r.model = customer.type == Easy.Domain.Common.Enums.ECustomerLoginType.password ?
                new AuthTokenRequestData()
                {
                    client_id = config.ClientId,
                    client_secret = config.ClientSecret,
                    grant_type = "password",
                    username = this.customer.username,
                    password = HttpUtility.UrlEncode(customer.password),
                    retailer_name = HttpUtility.UrlEncode(this.principal.RetailerName),
                    voId = this.principal.VoId
                }
                //"client_id=" + config.clientId +
                //    "&client_secret=" + config.clientSecret +
                //    "&grant_type=password" +
                //    "&username=" + customer.username +
                //    "&password=" + HttpUtility.UrlEncode(customer.password) +
                //    "&retailer_name=" + HttpUtility.UrlEncode(this.principal.RetailerName) +
                //    "&void=" + this.principal.VoId
            : null;
            //"client_id=" + config.clientId +
            //    "&client_secret=" + config.clientSecret +
            //    "&grant_type=password" +
            //    "&username=" + customer.username +
            //    "&birthdate=" + customer.birthday.ToString(Defaults.DefaultDateFormatIso) +
            //    "&retailer_name=" + HttpUtility.UrlEncode(this.principal.RetailerName) +
            //    "&void=" + this.principal.VoId;

            return r;
        }

        public string Key
        {
            get
            {
                return $"{ContainerContext.Current.Configuration.AppKey}:auth#{this.principal.Identity.Name}:{this.customer.username}";
            }
        }
    }

    public class AuthToken
    {
        public static int tolerance { get; set; } = 30;

        public DateTime validFrom { get; set; }

        public DateTime validTo
        {
            get
            {
                return validFrom.AddSeconds(token.expiresIn - tolerance);
            }
        }

        public bool isValid
        {
            get
            {
                return validTo > DateTime.Now;
            }
        }

        public DateTime lastUsage { get; set; }

        public string xtoken { get; set; }

        public TokenData token { get; set; }
    }

    public class TokenData
    {
        [JsonProperty("access_token")]
        public string accessToken { get; set; }

        [JsonProperty("expires_in")]
        public int expiresIn { get; set; }

        [JsonProperty("token_type")]
        public string tokenType { get; set; }

        public string scope { get; set; }

        [JsonProperty("refresh_token")]
        public string refreshToken { get; set; }
    }

    public class AuthTokenRequest : OteloBaseRequest
    {
        public class AuthTokenRequestData
        {
            public string client_id { get; set; }
            public string client_secret { get; set; }
            public string grant_type { get; set; }
            public string username { get; set; }
            public string password { get; set; }
            public string retailer_name { get; set; }
            [JsonProperty("void")]
            public string voId { get; set; }
        }

        //public new HttpMethod method { get; set; } = HttpMethod.Post;

        public AuthTokenRequest()
        {
            this.url = this.url = $"/oauth";
            this.method = HttpMethod.Post;
        }
    }

    public class AuthTokenResponse : OteloBaseResponse, IApiResponse<TokenData>
    {
        TokenData IApiResponse<TokenData>.data { get; set; }
    }
}
