namespace Light.Easy.Domain.Web.Utils.OpenIdConnect
{
    using System;
    using System.Net.Http;
    using System.Net.Http.Json;
    using System.Text.Json.Serialization;
    using System.Threading;
    using System.Threading.Tasks;
    using Microsoft.IdentityModel.Protocols;
    using Microsoft.IdentityModel.Protocols.OpenIdConnect;
    using Microsoft.IdentityModel.Tokens;

    public class LightConfigurationManager : BaseConfigurationManager, IConfigurationManager<OpenIdConnectConfiguration>
    {
        private readonly string discoveryEndpoint;
        private bool shouldQuery = false;
        private OpenIdConnectConfiguration openIdConnectConfiguration = new OpenIdConnectConfiguration();

        public LightConfigurationManager(string authorityUrl)
        {
            if (!authorityUrl.EndsWith("/"))
            {
                authorityUrl += "/";
            }

            this.discoveryEndpoint = $"{authorityUrl}.well-known/openid-configuration";

            this.shouldQuery = true;
        }

        public override async Task<BaseConfiguration> GetBaseConfigurationAsync(CancellationToken cancel)
        {
            return await this.GetConfigurationAsync(cancel);
        }

        public async Task<OpenIdConnectConfiguration> GetConfigurationAsync(CancellationToken cancel)
        {
            if (this.openIdConnectConfiguration == null || this.shouldQuery)
            {
                this.openIdConnectConfiguration = await this.GetOpenIdConnectConfigurationAsync(cancel);
                if (this.openIdConnectConfiguration != null)
                {
                    this.shouldQuery = false;
                }
            }

            return this.openIdConnectConfiguration;
        }

        public override void RequestRefresh()
        {
            this.shouldQuery = true;
        }

        private async Task<OpenIdConnectConfiguration> GetOpenIdConnectConfigurationAsync(CancellationToken cancellationToken)
        {
            using HttpClient httpClient = new HttpClient();
            DiscoveryResult result = await httpClient.GetFromJsonAsync<DiscoveryResult>(this.discoveryEndpoint, cancellationToken) ?? throw new Exception("Discovery result is null");

            if (string.IsNullOrEmpty(result.JwksUri))
            {
                throw new Exception("JwksUri is null");
            }

            string jsonWebKeySetstring = await httpClient.GetStringAsync(result.JwksUri, cancellationToken);

            if (string.IsNullOrEmpty(jsonWebKeySetstring))
            {
                throw new Exception("Empty jsonWebKeySet");
            }

            JsonWebKeySet jsonWebKeySet = new JsonWebKeySet(jsonWebKeySetstring);

            OpenIdConnectConfiguration openIdConnectConfiguration = new OpenIdConnectConfiguration()
            {
                JsonWebKeySet = jsonWebKeySet,
                Issuer = result.Issuer
            };

            var keys = openIdConnectConfiguration.JsonWebKeySet.GetSigningKeys();

            foreach (SecurityKey key in keys)
            {
                openIdConnectConfiguration.SigningKeys.Add(key);
            }

            return openIdConnectConfiguration;
        }

        private class DiscoveryResult
        {
            [JsonPropertyName("jwks_uri")]
            public string JwksUri { get; set; } = string.Empty;

            [JsonPropertyName("issuer")]
            public string Issuer { get; set; } = string.Empty;
        }
    }
}
