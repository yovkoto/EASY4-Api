namespace Light.Easy.Domain.Security
{
    using System;
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using System.Net.Http;
    using System.Reflection.Metadata.Ecma335;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Web.Utils;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using MongoDB.Driver;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using static Light.Easy.Domain.Common.Constants;

    public class SecurityHelper : ISecurityHelper
    {
        private static readonly double TolleranceMinutes = 5;

        private readonly ICache cache;

        private readonly ILogger logger;

        public SecurityHelper(
            ICache cache,
            ILogger logger)
        {
            this.cache = cache;

            this.logger = logger;
        }

        public static SecurityHelper CreateInstance() =>
            new SecurityHelper(
                EasyServiceLocator.ServiceProvider.GetService<ICache>(),
                EasyServiceLocator.ServiceProvider.GetService<ILogger>());

        public static JwtSecurityToken DecodeJwt(string token) => new JwtSecurityTokenHandler().ReadJwtToken(JwtToken.GetCode(token));

        public async Task<string> AutoAsync(string username)
        {
            string token = await Task.Run(() =>
            {
                return this.Auto(username);
            });

            return token;
        }

        public string Auto(string username)
        {
            var cached = this.GetCached(username).Result;

            var credentials = this.GetCredentials(username);

            // ko criteria -> crednetials should be there
            if (credentials != null)
            {
                if (cached == null || SecurityHelper.NeedsRefresh(cached.Token))
                {
                    var t = this.GetFromSso(credentials);

                    if (!string.IsNullOrEmpty(t))
                    {
                        if (cached == null)
                        {
                            cached = new JwtCache(username);
                        }

                        cached.Token = t;

                        // store it so other apps can use it as well.
                        this.Set(cached).Wait();
                    }
                }
            }
            else
            {
                throw new EasyException(ErrorCodes.Security.SystokenCredentials);
            }

            return cached.JwtToken.IdToken;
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

            var res = NetHelper.Run(
                new NetRequest()
                {
                    Url = NetPath.Combine(cfg.Url, "token.php"),
                    Method = HttpMethod.Post,
                    ContentType = HttpContentType.ApplicationFormUrlEncoded,
                    Headers = cfg.Headers,
                    Data = "grant_type=password&scope=openid+vodafone&username=" + credentials.Username + "&password=" + credentials.Password
                });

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

        public JwtCache(string usaername)
        {
            this.Username = Username;
        }

        public string Key => $"{Constants.Properties.Token}:{this.Username}";

        public string Username { get; set; }

        public string Token { get; set; }

        public JwtToken JwtToken => this.Token == null ? null : JsonConvert.DeserializeObject<JwtToken>(this.Token);
    }

    public class JwtToken
    {
        [JsonProperty("id_token")]
        public string IdToken { get; set; }

        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }

        public static string GetCode(string token) => token.Replace(Constants.AuthTypes.BearerSpace, string.Empty);
    }
}
