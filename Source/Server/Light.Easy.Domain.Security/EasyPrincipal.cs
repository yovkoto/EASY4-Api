namespace Light.Easy.Domain.Security
{
    using System;
    using System.Collections.Generic;
    using System.IdentityModel.Tokens.Jwt;
    using System.IO;
    using System.Linq;
    using System.Runtime.Serialization;
    using System.Security.Claims;
    using System.Security.Principal;
    using System.Text;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Microsoft.AspNetCore.Http;
    using Microsoft.IdentityModel.JsonWebTokens;
    using Microsoft.IdentityModel.Tokens;
    using static Light.Easy.Domain.Common.Constants;

    public class EasyPrincipal : ClaimsPrincipal, IPrincipal
    {
        public EasyPrincipal()
            : base()
        {
        }

        public EasyPrincipal(IEnumerable<ClaimsIdentity> identities)
            : base(identities)
        {
        }

        public EasyPrincipal(BinaryReader reader)
            : base(reader)
        {
        }

        public EasyPrincipal(IIdentity identity)
            : base(identity)
        {
        }

        public EasyPrincipal(IPrincipal principal)
            : base(principal)
        {
        }

        public string RetailerName => this.GetClaimValue(EasyClaimTypes.Dealer.RetailerName);

        public string Firstname => this.GetClaimValue(EasyClaimTypes.Dealer.Firstname);

        public string Surname => this.GetClaimValue(EasyClaimTypes.Dealer.Surname);

        public string VoId => this.GetClaimValue(EasyClaimTypes.Dealer.Void);

        public string FnVoid => this.GetClaimValue(EasyClaimTypes.Dealer.FnVoid);

        public string VPKN => this.GetClaimValue(EasyClaimTypes.Dealer.Vpkn);

        public EFraudRules FraudRules
        {
            get
            {
                var val = this.GetClaimValue(EasyClaimTypes.Dealer.FraudRules);

                if (val.IsNumeric())
                {
                    return (EFraudRules)int.Parse(val);
                }

                return EFraudRules.Undefiend;
            }
        }

        public EConfigRules ConfigRules
        {
            get
            {
                var val = this.GetClaimValue(EasyClaimTypes.Dealer.ConfigRules);

                if (val.IsNumeric())
                {
                    return (EConfigRules)int.Parse(val);
                }

                return EConfigRules.Undefined;
            }
        }

        public string UnitySalesId => this.GetClaimValue(EasyClaimTypes.Dealer.UnitySalesId);

        public string OrignalToken { get; private set; }

        public bool IsDealer
        {
            get
            {
                var c = this.Claims.Where(x => x.Type == EasyClaimTypes.Profile.STS.UserType).FirstOrDefault();

                if (c != null && c.Value != null && c.Value.IsNumeric())
                {
                    var i = int.Parse(c.Value);

                    return i == (int)EUserType.dealer;
                }

                return false;
            }
        }

        // v.g. commented this on 20231024 and added the bottom line from claims
        // public string Username => this.Identity?.Name;
        public string Username => (this.Identity == null || (this.Identity != null && this.Identity.Name == null)) ? this.GetClaimValue(EasyClaimTypes.Dealer.Username) : this.Identity.Name;

        public static string GetAuthorizationToken(EasyPrincipal me) => $"{AuthTypes.Bearer} {me.GetToken()}";

        public static Dictionary<string, string> GetAuthorization(EasyPrincipal me) => new Dictionary<string, string>()
        {
            { Security.Authorization, GetAuthorizationToken(me) }
        };

        public static string ToString(IPrincipal principal)
        {
            if (principal is EasyPrincipal user && user.Claims != null)
            {
                return $"{principal.Identity.Name} {string.Join(Defaults.DefaultListSeparator, user.Claims.Where(x => x.Type == ClaimTypes.Role).Select(x => x.Value))}";
            }

            return Defaults.NULL;
        }

        // do not use
        private static EasyPrincipal FromTokenNext(string jwtToken)
        {
            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Constants.Security.JwtKey));

            // Create the token validation parameters
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey, //new SymmetricSecurityKey(Convert.FromBase64String(signingKey)),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = false, // If you want to validate expiration, set to true
                ClockSkew = TimeSpan.Zero // To avoid any clock skew issues
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            try
            {
                // Validate the token and extract the ClaimsPrincipal
                ClaimsPrincipal principal = tokenHandler.ValidateToken(jwtToken.Replace(Constants.AuthTypes.BearerSpace, string.Empty), tokenValidationParameters, out SecurityToken validatedToken);

                // Return the ClaimsPrincipal (which is similar to IPrincipal)
                return (EasyPrincipal)principal;
            }
            catch (Exception ex)
            {
                // Handle validation failure or invalid token
                Console.WriteLine($"Token validation failed: {ex.Message}");
                return null;
            }
        }

        public static EasyPrincipal FromToken(string input)
        {
            if (!string.IsNullOrEmpty(input))
            {
                input = input.Replace(Constants.AuthTypes.BearerSpace, string.Empty);
            }

            var token = new JsonWebTokenHandler().ReadJsonWebToken(input);

            var nameClaim = token.Claims.FirstOrDefault(x => x.Type == ClaimsIdentity.DefaultNameClaimType);

            // g.p. When we use principal's username it is null without this operation
            var claims = token.Claims.ToList();

            if (nameClaim == null)
            {
                var uniqueNameClaim = token.Claims.FirstOrDefault(x => x.Type == "unique_name");

                if (uniqueNameClaim != null)
                {
                    claims.Add(new Claim(ClaimsIdentity.DefaultNameClaimType, uniqueNameClaim.Value));
                }
            }

            EasyPrincipal p = new EasyPrincipal(new EasyIdentity(claims))
            {
                OrignalToken = input
            };

            return p;
        }

        public static EasyPrincipal FromClaims(ClaimsPrincipal input) => new EasyPrincipal(input);

        public static EasyPrincipal Test(string name)
        {
            var p = new EasyPrincipal();

            var identity = new EasyIdentity();
            identity.AddClaim(new Claim(identity.NameClaimType, name));

            p.AddIdentity(identity);

            return p;
        }

        public static string GetToken(object input)
        {
            if (input == null)
            {
                throw new ArgumentNullException();
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Constants.Security.JwtKey));

            var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            var principal = input as EasyPrincipal;

            if (!string.IsNullOrEmpty(principal.OrignalToken))
            {
                return principal.OrignalToken;
            }

            // Create SecurityTokenDescriptor
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = principal.Identity as ClaimsIdentity,
                SigningCredentials = signingCredentials
            };

            // Create the token
            var tokenHandler = new JsonWebTokenHandler();

            return tokenHandler.CreateToken(tokenDescriptor);
        }

        //public static EasyPrincipal ForDemo(string username = null)
        //{
        //    if (string.IsNullOrEmpty(username))
        //    {
        //        username = "99999999-021";
        //    }

        //    return new EasyPrincipal(new EasyIdentity(new List<Claim>()
        //        {
        //            new Claim(EasyIdentity.DefaultNameClaimType, username),
        //            new Claim(EasyClaimTypes.Dealer.RetailerName, "lightds"),
        //            new Claim(EasyClaimTypes.Dealer.Void, "99999999"),
        //            new Claim(EasyClaimTypes.Dealer.Vpkn, "99999999"),
        //            new Claim(EasyClaimTypes.Dealer.FnVoid, "99999999"),
        //            new Claim(ClaimTypes.Role, Roles.Bridge.SmsSender),
        //            new Claim(ClaimTypes.Role, Roles.ProductOrder),
        //            new Claim(ClaimTypes.Role, Roles.ShopManager),
        //            new Claim(ClaimTypes.Role, Roles.OrderManager),
        //            new Claim(ClaimTypes.Role, Roles.E3User),
        //            new Claim(ClaimTypes.Role, Roles.Application.Des),
        //        }));
        //}

        public static EasyPrincipal FromContext(HttpContext context)
        {
            if (context != null && context.Request.Headers.ContainsKey(Security.Token))
            {
                return FromToken(context.Request.Headers[Security.Token].ToString());
            }
            else
            {
                return null;
            }
        }

        public static EasyPrincipal GetSystem()
            => EasyPrincipal.FromToken(SecurityHelper.CreateInstance().Auto(Constants.Users.UserSystem));

        //public static EasyPrincipal GetSystem()
        //{
        //    return new EasyPrincipal(new EasyIdentity(new List<Claim>()
        //    {
        //        new Claim(EasyIdentity.DefaultNameClaimType, "sys"),
        //        new Claim(EasyClaimTypes.Dealer.RetailerName, "lightds"),
        //        new Claim(EasyClaimTypes.Dealer.Void, "99999999"),
        //        new Claim(EasyClaimTypes.Dealer.Vpkn, "99999999"),
        //        new Claim(EasyClaimTypes.Dealer.FnVoid, "99999999"),
        //        new Claim(ClaimTypes.Role, Roles.PortalAdministrator),
        //    }));
        //}

        public static EasyPrincipal GetNew(List<Claim> claims)
        {
            return new EasyPrincipal(new EasyIdentity(claims));
        }

        public bool InAnyRole(params string[] roles)
        {
            foreach (string r in roles)
            {
                if (this.IsInRole(r))
                {
                    return true;
                }
            }

            return false;
        }

        public string GetToken() => GetToken(this);

        private string GetClaimValue(string key)
        {
            if (this.Claims != null)
            {
                var c = this.Claims.Where(c => c.Type == key).FirstOrDefault();

                return c?.Value;
            }

            return null;
        }

        public Dictionary<string, string> DecodeJwtToken(string jwtToken)
        {
            JsonWebTokenHandler handler = new JsonWebTokenHandler();
            
            JsonWebToken jsonToken = handler.ReadToken(jwtToken) as JsonWebToken ?? throw new InvalidOperationException("Invalid JWT token.");

            return jsonToken.Claims.ToDictionary(claim => claim.Type, claim => claim.Value);
        }

        public string GetClaimValue(string input, Dictionary<string, string> claims)
        {
            foreach (KeyValuePair<string, string> claim in claims)
            {
                string keySpliced = claim.Key.Split("/").Last();
                if (string.Equals(keySpliced, input, StringComparison.CurrentCultureIgnoreCase))
                {
                    return claim.Value;
                }
            }

            return null;
        }
    }
}
