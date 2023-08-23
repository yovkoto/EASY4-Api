namespace Light.Easy.Web.Vf.Domain.Model
{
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
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Vf.Domain.Request;
    using Light.Easy.Web.Vf.Domain.Response;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Threading.Tasks;
    using System.Web;
    using static Light.Easy.Domain.Common.Constants;
    using static Light.Easy.Web.Vf.Domain.Model.AuthTokenRequest;

    public class AuthTokenRepository : ICacheable
    {
        private readonly ICache cache;
        private readonly IBrandApiService brandApiService;

        private EasyPrincipal principal;
        private CustomerLogin customer;

        public string Key => $"{ContainerContext.Current.Configuration.AppKey}:auth#{this.principal.Identity.Name}:{MsisdnHelper.ToGermanMsisdn(this.customer.Username)}";

        public AuthTokenRepository(ICache cache, IBrandApiService brandApiService)
        {
            this.cache = cache;
            this.brandApiService = brandApiService;
        }

        public async Task<AuthToken> Get(OperationContext context, bool forceNew = false)
        {
            this.principal = context.Principal;

            this.customer = context.Model as CustomerLogin;

            var token = forceNew ? null : await this.cache.GetObjectAsync<AuthToken>(this);

            if (token == null) // || !token.isValid)
            {
                IApiResponse<TokenData> res = this.brandApiService.Run<AuthTokenResponse, TokenData>(this.GetRequest(context));

                if (!res.Ok)
                    throw new EasyException(ErrorCodes.Customer.AuthTokenFailed, res.Data.Error);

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
                    throw new EasyException(ErrorCodes.Customer.AtuhTokenExpired);

                token.LastUsage = DateTime.Now;
            }

            await this.cache.SetObjectAsync(this.Key, token, Defaults.CustomerCacheLifetime);
            return token;
        }

        AuthTokenRequest GetRequest(OperationContext context)
        {
            AuthTokenRequest tokenRequest = new AuthTokenRequest() { Operation = context };
            EasyConnection config = ContainerContext.Current.Configuration.Local.Interfaces.Where(x => x.Id == InterfaceKeys.ApiBrand).First();

            if (string.IsNullOrEmpty(this.customer.Password))
                throw new EasyException(ErrorCodes.Customer.PasswordEmpty);

            tokenRequest.Model = this.customer.Type == Easy.Domain.Common.Enums.ECustomerLoginType.password ?
                new AuthTokenRequestData()
                {
                    ClientId = config.ClientId,
                    ClientSecret = config.ClientSecret,
                    GrantType = "password",
                    Username = this.customer.Username,
                    Password = this.customer.Password, // HttpUtility.UrlEncode(customer.Password),
                    RetailerName = HttpUtility.UrlEncode(this.principal.RetailerName),
                    VoId = this.principal.VoId
                }
            : null;
            return tokenRequest;
        }

    }

    public class AuthToken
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
    }

    public class AuthTokenRequest : VfBaseRequest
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

            [JsonProperty("retailer_name")]
            public string RetailerName { get; set; }

            [JsonProperty("void")]
            public string VoId { get; set; }
        }

        public AuthTokenRequest()
        {
            this.Url = this.Url = $"/oauth";
            this.Method = HttpMethod.Post;
        }
    }

    public class AuthTokenResponse : VfBaseResponse, IApiResponse<TokenData>
    {
        TokenData IApiResponse<TokenData>.Data { get; set; }
        public NetResult Result { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public Dictionary<string, string> Headers { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string GetHeaders() => throw new NotImplementedException();
    }
}
