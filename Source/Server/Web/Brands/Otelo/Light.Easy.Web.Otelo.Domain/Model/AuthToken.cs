namespace Light.Easy.Web.Otelo.Domain.Model
{
    using System;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;
    using System.Web;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Otelo.Domain.Request;
    using Light.Easy.Web.Otelo.Domain.Response;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;
    using static Light.Easy.Web.Otelo.Domain.Model.AuthTokenRequest;

    public class AuthTokenRepository : ICacheable
    {
        private EasyPrincipal principal;
        private CustomerLogin customer;
        private readonly ICache cache;
        private readonly IBrandApiService brandApiService;

        public AuthTokenRepository(
            IBrandApiService brandApiService,
            ICache cache)
        {
            this.brandApiService = brandApiService;
            this.cache = cache;
        }

        public async Task<AuthToken> Get(OperationContext context, bool forceNew = false)
        {
            this.principal = context.Principal;

            this.customer = context.Model as CustomerLogin;

            var token = forceNew ? null : await this.cache.GetObjectAsync<AuthToken>(this);

            if (token == null) // || !token.isValid)
            {
                var res = this.brandApiService.Run<AuthTokenResponse, TokenData>(this.GetRequest(context));

                if (!res.Ok)
                {
                    throw new EasyException(ErrorCodes.Customer.AuthTokenFailed, res.Data.Error);
                }

                token = new AuthToken()
                {
                    Token = res.Data,
                    LastUsage = DateTime.Now,
                    ValidFrom = DateTime.Now,
                };
            }
            else
            {
                if (token.ValidTo < DateTime.Now)
                {
                    throw new EasyException(ErrorCodes.Customer.AtuhTokenExpired);
                }

                token.LastUsage = DateTime.Now;
            }

            await this.cache.SetObjectAsync(this.Key, token, this.customer.Type == ECustomerLoginType.mtan ? Defaults.CustomerOteloCacheLifetime : Defaults.CustomerCacheLifetime);

            return token;
        }

        public static AuthToken GetMagmaBasicAuth()
        {
            EasyConnection config = ContainerContext.Current.Configuration.Local.Interfaces.First(x => x.Id == InterfaceKeys.ApiBrand);
            var credentials = $"{config.Username}:{config.Password}";
            string credentialsBase64 = Convert.ToBase64String(Encoding.ASCII.GetBytes(credentials));

            return new AuthToken
            {
                Token = new TokenData
                {
                    AccessToken = credentialsBase64
                }
            };
        }

        private AuthTokenRequest GetRequest(OperationContext context)
        {
            AuthTokenRequest r = new AuthTokenRequest { Operation = context };

            EasyConnection config = ContainerContext.Current.Configuration.Local.Interfaces.First(x => x.Id == InterfaceKeys.ApiBrand);

            if (string.IsNullOrEmpty(this.customer.Password) && this.customer.Type != ECustomerLoginType.mtan && this.customer.Type != ECustomerLoginType.skipTan)
            {
                throw new EasyException(ErrorCodes.Customer.PasswordEmpty);
            }

            if (this.customer.Type == ECustomerLoginType.mtan && !string.IsNullOrEmpty(this.customer.Mtan))
            {
                r.Model = new AuthTokenRequestData()
                {
                    ClientId = config.ClientId,
                    ClientSecret = config.ClientSecret,
                    GrantType = "mtan",
                    Username = this.customer.Username,
                    Mtan = this.customer.Mtan,
                    RetailerName = HttpUtility.UrlEncode(this.principal.RetailerName),
                    VoId = this.principal.VoId
                };
            }
            else if (this.customer.Type == ECustomerLoginType.skipTan && !string.IsNullOrEmpty(this.customer.SkipReason))
            {
                r.Model = new AuthTokenRequestData()
                {
                    ClientId = config.ClientId,
                    ClientSecret = config.ClientSecret,
                    GrantType = "skip",
                    Username = this.customer.Username,
                    //RetailerName = HttpUtility.UrlEncode(this.principal.RetailerName),
                    //VoId = this.principal.VoId,
                    SkipReason = this.customer.SkipReason
                };

                r.Url += "?channel=POS";
            }
            else
            {
                r.Model = new AuthTokenRequestData()
                {
                    ClientId = config.ClientId,
                    ClientSecret = config.ClientSecret,
                    GrantType = "password",
                    Username = this.customer.Username,
                    Password = this.customer.Password, // HttpUtility.UrlEncode(customer.Password),
                    RetailerName = HttpUtility.UrlEncode(this.principal.RetailerName),
                    VoId = this.principal.VoId
                };
            }

            return r;
        }

        public string Key => $"{ContainerContext.Current.Configuration.AppKey}:auth#{this.principal.Identity.Name}:{MsisdnHelper.ToGermanMsisdn(this.customer.Username)}";
    }

    public class AuthToken : BaseModelContext<string>, IContainsError
    {
        public static int Tolerance { get; set; } = 30;

        public DateTime ValidFrom { get; set; }

        public DateTime ValidTo => this.ValidFrom.AddSeconds(this.Token.ExpiresIn - Tolerance);

        public bool IsVaIid => this.ValidTo > DateTime.Now;

        public DateTime LastUsage { get; set; }

        public string xtoken { get; set; }

        public TokenData Token { get; set; }
    }

    public class TokenData : BaseModelContext<string>, IContainsError
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        public string Scope { get; set; }

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }

        [JsonProperty("market")]
        public string Market { get; set; }
    }

    public class AuthTokenRequest : OteloBaseRequest
    {
        public class AuthTokenRequestData
        {
            [JsonProperty("client_id")]
            public string ClientId { get; set; }

            [JsonProperty("client_secret")]
            public string ClientSecret { get; set; }

            [JsonProperty("grant_type")]
            public string GrantType { get; set; }

            public string Username { get; set; }

            public string Password { get; set; }

            [JsonProperty("mtan")]
            public string Mtan { get; set; }

            [JsonProperty("retailer_name")]
            public string RetailerName { get; set; }

            [JsonProperty("void")]
            public string VoId { get; set; }

            [JsonProperty("skip_reason", NullValueHandling = NullValueHandling.Ignore)]
            public string SkipReason { get; set; }
        }

        public AuthTokenRequest()
        {
            this.Url = this.Url = $"/oauth";
            this.Method = HttpMethod.Post;
        }
    }

    public class AuthTokenResponse : OteloBaseResponse, IApiResponse<TokenData>
    {
        TokenData IApiResponse<TokenData>.Data { get; set; }
    }
}
