namespace Light.Easy.Scim.Web
{
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using System;
    using System.IO;
    using System.Net.Http.Headers;
    using System.Security.Claims;
    using System.Text;
    using System.Text.Encodings.Web;
    using System.Threading.Tasks;

    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private class BasicAuthCreds
        {
            public string UserName { get; set; }
            public string Password { get; set; }
        }

        private const string HeaderName = "Authorization";

        private static object lockObject = new object();
        private static BasicAuthCreds basicAuthCredentials;

        private static BasicAuthCreds BasicAuthCredentials
        {
            get
            {
                if (basicAuthCredentials == null)
                {
                    lock (lockObject)
                    {
                        if (basicAuthCredentials == null)
                        {
                            var json = File.ReadAllText("Data/BasicAuth.json");
                            basicAuthCredentials = JsonConvert.DeserializeObject<BasicAuthCreds>(json);
                        }
                    }
                }

                return basicAuthCredentials;
            }
        }

        public BasicAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
            : base(options, logger, encoder)
        { }

#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
        protected async override Task<AuthenticateResult> HandleAuthenticateAsync()
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        {
            var endpoint = Context.GetEndpoint();
            if (endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null)
            {
                return AuthenticateResult.NoResult();
            }

            if (!Request.Headers.ContainsKey(HeaderName))
            {
                return AuthenticateResult.Fail($"No authorization header. Path: {Request.Path.Value}, Client IP :{Request.HttpContext?.Connection?.RemoteIpAddress}");
            }

            try
            {
                var authHeader = AuthenticationHeaderValue.Parse(Request.Headers[HeaderName]);
                var credentialBytes = Convert.FromBase64String(authHeader.Parameter);

                var credentialsStr = Encoding.UTF8.GetString(credentialBytes);

                if (!string.IsNullOrWhiteSpace(credentialsStr))
                {
                    var credentials = credentialsStr.Split([':'], 2);
                    var username = credentials[0];

                    if (username == BasicAuthCredentials.UserName)
                    {
                        if (credentials.Length > 1)
                        {
                            var password = credentials[1];

                            if (password == BasicAuthCredentials.Password)
                            {
                                var claims = new[] { new Claim(ClaimTypes.Name, username) };
                                var identity = new ClaimsIdentity(claims, Scheme.Name);
                                var principal = new ClaimsPrincipal(identity);
                                var ticket = new AuthenticationTicket(principal, Scheme.Name);

                                return AuthenticateResult.Success(ticket);
                            }
                        }
                    }
                }

                return AuthenticateResult.Fail("Wrong credentials.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Auth error");
                return AuthenticateResult.Fail(ex.Message);
            }
        }
    }
}
