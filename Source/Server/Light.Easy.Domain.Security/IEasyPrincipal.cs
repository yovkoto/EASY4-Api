namespace Light.Easy.Domain.Security
{
    using Light.Easy.Domain.Common;
    using Microsoft.AspNetCore.Http;
    using Microsoft.IdentityModel.Tokens;
    using System;
    using System.Collections.Generic;
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using System.Security.Principal;
    using System.Text;
    using System.Linq;

    public class EasyPrincipal : ClaimsPrincipal, IPrincipal
    {
        EasyIdentity identity;

        public new IIdentity Identity { get { return this.identity; } }

        public List<string> Roles { get; private set; }

        public new IEnumerable<Claim> Claims { get; private set; }

        public string Username
        {
            get {
                return this.identity != null ? this.identity.Name : null;
            }
        }

        public new bool IsInRole(string role)
        {
            return this.Roles != null && this.Roles.Contains(role);
        }

        public string GetToken() 
        {
            return EasyPrincipal.GetToken(this);
        }

        public static string GetToken(object input) {
            if (input == null) throw new ArgumentNullException();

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
                username = "99999999-004";

            return new EasyPrincipal()
            {
                identity = new EasyIdentity()
                {
                    Name = username,
                },
                Claims = new List<Claim>() {
                    new Claim(EasyClaimTypes.Dealer.RetailerName, "lightds"),
                    new Claim(EasyClaimTypes.Dealer.Void, "99999999"),
                    new Claim(EasyClaimTypes.Dealer.Vpkn, "99999999"),
                    new Claim(EasyClaimTypes.Dealer.FnVoid, "99999999"),
                },
                Roles = roles ?? "user".Split(';').ToList()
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
                Claims = new List<Claim>() {
                    new Claim(EasyClaimTypes.Dealer.RetailerName, "lightds"),
                    new Claim(EasyClaimTypes.Dealer.Void, "99999999"),
                    new Claim(EasyClaimTypes.Dealer.Vpkn, "99999999"),
                    new Claim(EasyClaimTypes.Dealer.FnVoid, "99999999"),
                },
                Roles = Common.Roles.PortalAdministrator.Split(';').ToList()
            };
        }

        public static EasyPrincipal FromContext(HttpContext context)
        {
            var jwt = new JwtSecurityTokenHandler();

            EasyPrincipal p = new EasyPrincipal()
            {
                identity = new EasyIdentity(),
                Roles = new List<string>()
            };

            if (context.Request.Headers.ContainsKey(Constants.Security.Token))
            {
                return FromToken(context.Request.Headers[Constants.Security.Token].ToString().Replace("Bearer ", ""));
            }

            return p;
        }

        public static EasyPrincipal FromToken(string input)
        {
            var jwt = new JwtSecurityTokenHandler();

            EasyPrincipal p = new EasyPrincipal()
            {
                identity = new EasyIdentity(),
                Roles = new List<string>()
            };

            var token = jwt.ReadJwtToken(input);

            p.Claims = token.Claims;

            foreach (var c in token.Claims)
            {
                if (c.Type == ClaimTypes.Role)
                {
                    p.Roles.Add(c.Value);
                }

                if (c.Type == ClaimTypes.Name || c.Type == "unique_name")
                {
                    p.identity.Name = c.Value;
                    p.identity.IsAuthenticated = true;
                }
            }

            return p;
        }

        public static EasyPrincipal Test(string name)
        {
            var p = new EasyPrincipal()
            {
                Roles = "user".Split(';').ToList()
            };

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
                res.Add(c);
            //foreach (var r in this.Roles)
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

        public string RetailerName
        {
            get
            {
                return this.GetClaimValue(EasyClaimTypes.Dealer.RetailerName);
            }
        }

        public string VoId
        {
            get
            {
                return this.GetClaimValue(EasyClaimTypes.Dealer.Void);
            }
        }
    }

    public class EasyIdentity : IIdentity
    {
        //[JsonIgnore]
        public string AuthenticationType { get; set; }

        public bool IsAuthenticated { get; set; }

        public string Name { get; set; }
    }
}
