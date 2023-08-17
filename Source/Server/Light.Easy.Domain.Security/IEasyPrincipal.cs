namespace Light.Easy.Domain.Security
{
    using System;
    using System.Collections.Generic;
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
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
        EasyIdentity identity;

        public new IIdentity Identity
        {
            get { return this.identity; }
        }

        public new IEnumerable<Claim> Claims { get; private set; }

        public string Username
        {
            get
            {
                return this.identity != null ? this.identity.Name : null;
            }
        }

        public string GetToken()
        {
            return EasyPrincipal.GetToken(this);
        }

        public static string GetAuthorizationToken(EasyPrincipal me) => $"{Constants.AuthTypes.Bearer} {me.GetToken()}";

        public static Dictionary<string, string> GetAuthorization(EasyPrincipal me) => new Dictionary<string, string>()
        {
            { Constants.Security.Authorization, EasyPrincipal.GetAuthorizationToken(me) }
        };

        public static string GetToken(object input)
        {
            if (input == null)
            {
                throw new ArgumentNullException();
            }

            var principal = input as EasyPrincipal;

            var tokenHandler = new JwtSecurityTokenHandler();

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Constants.Security.JwtKey));

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

            var header = new JwtHeader(credentials);

            var payload = new JwtPayload(principal.GetClaims());

            var secToken = new JwtSecurityToken(header, payload);

            var handler = new JwtSecurityTokenHandler();

            // Token to String so you can use it in your client
            return handler.WriteToken(secToken);
        }

        public static EasyPrincipal ForDemo(string username = null, List<string> roles = null)
        {
            if (username == null)
            {
                username = "99999999-004";
            }

            return new EasyPrincipal()
            {
                identity = new EasyIdentity()
                {
                    Name = username,
                },
                Claims = new List<Claim>()
                {
                    new Claim(EasyClaimTypes.Dealer.RetailerName, "lightds"),
                    new Claim(EasyClaimTypes.Dealer.Void, "99999999"),
                    new Claim(EasyClaimTypes.Dealer.Vpkn, "99999999"),
                    new Claim(EasyClaimTypes.Dealer.FnVoid, "99999999"),
                    new Claim(ClaimTypes.Role, Roles.Bridge.SmsSender),
                    new Claim(ClaimTypes.Role, Roles.ProductOrder),
                    new Claim(ClaimTypes.Role, Roles.ShopManager),
                    new Claim(ClaimTypes.Role, Roles.OrderManager),
                    new Claim(ClaimTypes.Role, Roles.E3User)
                },
            };
        }

        public static EasyPrincipal GetSystem()
        {
            return new EasyPrincipal()
            {
                identity = new EasyIdentity()
                {
                    Name = "sys",
                },
                Claims = new List<Claim>()
                {
                    new Claim(EasyClaimTypes.Dealer.RetailerName, "lightds"),
                    new Claim(EasyClaimTypes.Dealer.Void, "99999999"),
                    new Claim(EasyClaimTypes.Dealer.Vpkn, "99999999"),
                    new Claim(EasyClaimTypes.Dealer.FnVoid, "99999999"),
                    new Claim(ClaimTypes.Role, Roles.PortalAdministrator),
                },
            };
        }

        public string GetEmployeeNameForEpos()
        {
            var s = $"{this.Firstname.Trim()} {this.Surname.Trim()}".Trim();

            return s.Length > 20 ? s.Substring(0, 20) : s;
        }

        public bool InAnyRole(string[] roles)
        {
            foreach (var r in roles)
            {
                if (this.IsInRole(r))
                {
                    return true;
                }
            }

            return false;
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

        public static string ToString(IPrincipal principal)
        {
            var user = principal as EasyPrincipal;
            if (user != null && user.Claims != null)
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
            if (nameClaim == null)
            {
                nameClaim = token.Claims.FirstOrDefault(x => x.Type == "unique_name");
            }

            EasyPrincipal p = new EasyPrincipal()
            {
                identity = new EasyIdentity()
                {
                    Name = nameClaim?.Value,
                    IsAuthenticated = nameClaim != null
                },
                Claims = token.Claims,
            };

            var ci = new ClaimsIdentity(p.Claims); // .Where(claimType => claimType.Type == ClaimTypes.Role));

            p.AddIdentity(ci);

            return p;
        }

        public static EasyPrincipal Test(string name)
        {
            var p = new EasyPrincipal();

            p.identity = new EasyIdentity()
            {
                Name = name
            };

            return p;
        }

        public IEnumerable<Claim> GetClaims()
        {
            List<Claim> res = new List<Claim>();

            res.Add(new Claim(ClaimTypes.Name, this.identity.Name));

            foreach (var c in this.Claims)
            {
                res.Add(c);
            }

            // foreach (var r in this.Roles)
            //    res.Add(new Claim(ClaimTypes.Role, r));
            return res;
        }

        string GetClaimValue(string key)
        {
            if (this.Claims != null)
            {
                var c = this.Claims.Where(c => c.Type == key).FirstOrDefault();

                return c != null ? c.Value : null;
            }

            return null;
        }

        public static EasyPrincipal FromClaims(ClaimsPrincipal input)
        {
            var ep = new EasyPrincipal()
            {
                Claims = input.Claims
            };

            ep.AddIdentities(input.Identities);

            return ep;
        }

        public string RetailerName
        {
            get
            {
                return this.GetClaimValue(EasyClaimTypes.Dealer.RetailerName);
            }
        }

        public string Firstname
        {
            get
            {
                return this.GetClaimValue(EasyClaimTypes.Dealer.Firstname);
            }
        }

        public string Surname
        {
            get
            {
                return this.GetClaimValue(EasyClaimTypes.Dealer.Surname);
            }
        }

        public string VoId
        {
            get
            {
                return this.GetClaimValue(EasyClaimTypes.Dealer.Void);
            }
        }

        public string FnVoid
        {
            get
            {
                return this.GetClaimValue(EasyClaimTypes.Dealer.FnVoid);
            }
        }

        public string VPKN
        {
            get
            {
                return this.GetClaimValue(EasyClaimTypes.Dealer.Vpkn);
            }
        }

        public string UnitySalesId
        {
            get
            {
                return this.GetClaimValue(EasyClaimTypes.Dealer.UnitySalesId);
            }
        }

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
    }

    public class EasyIdentity : IIdentity
    {
        // [JsonIgnore]
        public string AuthenticationType { get; set; }

        public bool IsAuthenticated { get; set; }

        public string Name { get; set; }
    }
}
