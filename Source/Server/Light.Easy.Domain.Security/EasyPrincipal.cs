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
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Microsoft.AspNetCore.Http;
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

        protected EasyPrincipal(SerializationInfo info, StreamingContext context)
            : base(info, context)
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

        public static EasyPrincipal FromToken(string input)
        {
            if (!string.IsNullOrEmpty(input))
            {
                input = input.Replace("Bearer ", string.Empty);
            }

            var token = new JwtSecurityTokenHandler().ReadJwtToken(input);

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

            EasyPrincipal p = new EasyPrincipal(new EasyIdentity(claims));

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

            var principal = input as EasyPrincipal;

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Constants.Security.JwtKey));

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

            var header = new JwtHeader(credentials);

            var payload = new JwtPayload(principal.GetClaims());

            var secToken = new JwtSecurityToken(header, payload);

            var handler = new JwtSecurityTokenHandler();

            // Token to String so you can use it in your client
            return handler.WriteToken(secToken);
        }

        public static EasyPrincipal ForDemo(string username = null)
        {
            if (string.IsNullOrEmpty(username))
            {
                username = "99999999-021";
            }

            return new EasyPrincipal(new EasyIdentity(new List<Claim>()
                {
                    new Claim(EasyIdentity.DefaultNameClaimType, username),
                    new Claim(EasyClaimTypes.Dealer.RetailerName, "lightds"),
                    new Claim(EasyClaimTypes.Dealer.Void, "99999999"),
                    new Claim(EasyClaimTypes.Dealer.Vpkn, "99999999"),
                    new Claim(EasyClaimTypes.Dealer.FnVoid, "99999999"),
                    new Claim(ClaimTypes.Role, Roles.Bridge.SmsSender),
                    new Claim(ClaimTypes.Role, Roles.ProductOrder),
                    new Claim(ClaimTypes.Role, Roles.ShopManager),
                    new Claim(ClaimTypes.Role, Roles.OrderManager),
                    new Claim(ClaimTypes.Role, Roles.E3User),
                    new Claim(ClaimTypes.Role, Roles.Application.Des),
                }));
        }

        public static EasyPrincipal FromContext(HttpContext context)
        {
            if (context != null && context.Request.Headers.ContainsKey(Security.Token))
            {
                return FromToken(context.Request.Headers[Security.Token].ToString());
            }
            else
            {
                return null; // throw new EasyException(ErrorCodes.Internal.AuthorizationNoContext);
            }
        }

        /// <summary>
        /// Will extract the Auth header value.
        /// </summary>
        /// <param name="context">Current <see cref="HttpContext"/>.</param>
        /// <returns>Token otr null.</returns>
        public static string GetAuth(HttpContext context) => context.Request.Headers.Keys.Contains(Security.Token) ? context.Request.Headers[Security.Token].ToString() : null;

        public static EasyPrincipal GetSystem()
        {
            return new EasyPrincipal(new EasyIdentity(new List<Claim>()
                {
                    new Claim(EasyIdentity.DefaultNameClaimType, "sys"),
                    new Claim(EasyClaimTypes.Dealer.RetailerName, "lightds"),
                    new Claim(EasyClaimTypes.Dealer.Void, "99999999"),
                    new Claim(EasyClaimTypes.Dealer.Vpkn, "99999999"),
                    new Claim(EasyClaimTypes.Dealer.FnVoid, "99999999"),
                    new Claim(ClaimTypes.Role, Roles.PortalAdministrator),
                }));
        }

        public static EasyPrincipal GetNew(List<Claim> claims)
        {
            return new EasyPrincipal(new EasyIdentity(claims));
        }

        public string GetEmployeeNameForEpos()
        {
            var s = $"{this.Firstname.Trim()} {this.Surname.Trim()}".Trim();

            return s.Length > 20 ? s.Substring(0, 20) : s;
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

        public IEnumerable<Claim> GetClaims()
        {
            List<Claim> res = new List<Claim>();

            // res.Add(new Claim(ClaimTypes.Name, this.identity.Name));
            foreach (var c in this.Claims)
            {
                res.Add(c);
            }

            // foreach (var r in this.Roles)
            //    res.Add(new Claim(ClaimTypes.Role, r));
            return res;
        }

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

            JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
            JwtSecurityToken jsonToken = handler.ReadToken(jwtToken) as JwtSecurityToken
                                         ?? throw new InvalidOperationException("Invalid JWT token.");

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
