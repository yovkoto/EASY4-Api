namespace Light.Easy.Brand.BusinessLogic.Helper
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.Extensions.Logging;
    using MongoDB.Driver;
    using System;
    using System.Collections.Generic;
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using System.Net.Http;
    using System.Reflection;
    using System.Text;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;
    using static System.Runtime.InteropServices.JavaScript.JSType;

    public class JwtHelper
    {
        private static readonly double TolleranceMinutes = 5;

        private readonly object __lock = new object();

        private readonly ICache cache;

        private readonly ILogger<JwtHelper> logger;

        private readonly IBrandApiService apiService;

        public JwtHelper(
            ICache cache,
            ILogger<JwtHelper> logger,
            IBrandApiService apiService)
        {
            this.cache = cache;

            this.logger = logger;

            this.apiService = apiService;
        }

        /// <summary>
        /// This function will ensure that we allways have a valid token for the systemuser. The token is cached in the memmory and stored in the db aswell.
        /// </summary>
        /// <param name="username">Yhe username which has to have a jwt token from sso.</param>
        /// <returns>Jwt token for the given user.</returns>
        /// <exception cref="TrustlightException">If one of the main config fails - GetUser from config or login to sso.</exception>
        public async Task<string> Auto(string username)
        {
            var cached = await this.GetCached(username);

            var credentials = this.GetCredentials(username);

            // ko criteria -> crednetials should be there
            if (credentials != null)
            {
                if (cached != null && JwtHelper.NeedsRefresh(cached.Token))
                {
                    var t = this.GetFromSso(credentials);

                    if (!string.IsNullOrEmpty(t))
                    {
                        cached.Token = t;

                        // store it so other apps can use it as well.
                        await this.Set(cached);
                    }
                }
            }
            else
            {
                throw new EasyException(ErrorCodes.Security.SystokenCredentials);
            }

            return cached.Token;
        }

        private static bool NeedsRefresh(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return true;
            }

            JwtSecurityToken jwtSecurityToken;

            try
            {
                jwtSecurityToken = new JwtSecurityToken(token);
            }
            catch (Exception)
            {
                return false;
            }

            return jwtSecurityToken.ValidTo < DateTime.UtcNow.AddMinutes(-TolleranceMinutes);
        }

        private string GetFromSso(NetCredentials credentials)
        {
            var cfg = ContainerContext.Current.Configuration.Api.Where(x => x.Key == InterfaceKeys.SsoOidc).First();

            var res = this.apiService.RunLog(
                new NetRequest()
                {
                    Url = NetPath.Combine(cfg.Url, "token.php"),
                    Method = HttpMethod.Post,
                    ContentType = HttpContentType.ApplicationFormUrlEncoded,
                    Headers = cfg.Headers,
                    Data = "grant_type=password&scope=openid+vodafone&username=" + credentials.Username + "&password=" + credentials.Password
                }, new Easy.Domain.Security.OperationContext()
                {
                    Id = Guid.NewGuid()
                }
             );

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return res.Raw;
            }

            return null;
        }

        private async Task<JwtCache> GetCached(string username) => await this.cache.GetObjectAsync<JwtCache>(new JwtCache(username));

        private NetCredentials GetCredentials(string username)
        {
            var entity = ContainerContext.Current.Configuration.Users.UserRules.Where(x => x.Username == username)
                .FirstOrDefault();

            if (entity != null)
            {
                return new NetCredentials(entity.Username, entity.Password);
            }

            this.logger.LogError("Impossible to get sysuser");

            return null;
        }

        private async Task Set(JwtCache data)
        {
            await this.cache.SetObjectAsync(data);
        }
    }

    public class JwtCache : ICacheable
    {
        public JwtCache() { }

        public JwtCache(string usaername) { }

        public string Key => $"{Constants.Properties.Token}:{this.Username}";

        public string Username { get; set; }

        public string Token { get; set; }
    }
}
