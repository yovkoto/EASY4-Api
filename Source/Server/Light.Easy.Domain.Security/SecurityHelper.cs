namespace Light.Easy.Domain.Security
{
    using System;
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using System.Net.Http;
    using System.Reflection.Metadata.Ecma335;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Text.Json;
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
            ILogger<SecurityHelper> logger)
        {
            this.cache = cache;

            this.logger = logger;
        }

        public static SecurityHelper CreateInstance() =>
            new SecurityHelper(
                EasyServiceLocator.ServiceProvider.GetService<ICache>(),
                EasyServiceLocator.ServiceProvider.GetService<ILogger<SecurityHelper>>());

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

            Console.WriteLine("Get token for " + JsonConvert.SerializeObject(credentials));

            // ko criteria -> crednetials should be there
            if (credentials != null)
            {
                if (cached == null || SecurityHelper.NeedsRefresh(cached))
                {
                    var t = this.GetFromSso(credentials);

                    if (!string.IsNullOrEmpty(t))
                    {
                        cached = new JwtCache(username)
                        {
                            Token = t
                        };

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

        private static bool NeedsRefresh(JwtCache token)
        {
            if (token == null || token.JwtToken == null)
            {
                return true;
            }

            return SecurityHelper.NeedsRefresh(token.JwtToken.IdToken);
        }

        private static bool NeedsRefresh(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return true;
            }

            DateTime? exp = Defaults.FirstDate;

            try
            {
                // Create a new JwtSecurityTokenHandler to read the token
                var tokenHandler = new JwtSecurityTokenHandler();

                // Parse the token to extract the claims
                var jwtToken = tokenHandler.ReadJwtToken(token);

                // Extract the 'exp' claim
                var expClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp)?.Value;

                if (expClaim != null)
                {
                    exp = DateTimeOffset.FromUnixTimeSeconds(long.Parse(expClaim)).DateTime;
                }
                else
                {
                    exp = SecurityHelper.ManuallyGetExp(token);
                }
            }
            catch (Exception)
            {
                return true;
            }

            return DateTime.UtcNow > exp.Value.AddMinutes(-TolleranceMinutes);
        }

        // Helper method to decode Base64Url
        private static byte[] Base64UrlDecode(string input)
        {
            string base64 = input.Replace('-', '+').Replace('_', '/');

            switch (input.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }

            return Convert.FromBase64String(base64);
        }

        private static DateTime? ManuallyGetExp(string token)
        {
            // Try manually since pure json (Header, Payload, Signature)
            string[] parts = token.Split('.');

            if (parts.Length != 3)
            {
                //this.logger.LogError("Invalid JWT format.");
            }

            // Decode the payload (Base64Url encoded)
            string payload = parts[1];

            string jsonPayload = Encoding.UTF8.GetString(Base64UrlDecode(payload));

            // Parse the JSON payload
            var jsonDoc = JsonDocument.Parse(jsonPayload);

            if (jsonDoc.RootElement.TryGetProperty("exp", out JsonElement expElement))
            {
                // Extract 'exp' and convert it to a DateTime
                long exp = expElement.GetInt64();

                return DateTimeOffset.FromUnixTimeSeconds(exp).DateTime;
            }
            else
            {
                //this.logger.LogError("Expiration claim (exp) not found in the token payload.");
            }

            return null;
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

            Console.Write("Res from sso: " + JsonConvert.SerializeObject(res));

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

        public JwtCache(string username)
        {
            this.Username = username;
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
