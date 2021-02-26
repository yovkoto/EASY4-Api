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
using System.Text.Json.Serialization;

namespace Light.Easy.Domain.Security
{
    public class EasyPrincipal : ClaimsPrincipal, IPrincipal
    {
        EasyIdentity identity;

        public new IIdentity Identity { get { return this.identity; } }

        public List<string> Roles { get; private set; }

        public string vodafoneId {
            get {
                if (!string.IsNullOrEmpty(this.identity.Name) && this.identity.Name.Length > 8) {
                    return this.identity.Name.Substring(0,8);
                }

                return null;
            }
        }

        public new IEnumerable<Claim> Claims { get; private set; }

        public new bool IsInRole(string role)
        {
            return this.Roles != null && this.Roles.Contains(role);
        }
        
        public static string GetToken(object input) {
            if (input == null) throw new ArgumentNullException();

            var principal = input as EasyPrincipal;

            var tokenHandler = new JwtSecurityTokenHandler();

            var securityKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(Encoding.UTF8.GetBytes(Constants.Security.JwtKey));

            var credentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

            var header = new JwtHeader(credentials);

            var payload = new JwtPayload(principal.GetClaims());

            var secToken = new JwtSecurityToken(header, payload);

            var handler = new JwtSecurityTokenHandler();

            // Token to String so you can use it in your client
            return handler.WriteToken(secToken);
        }

        public static EasyPrincipal ForDemo(string username = null) {
            if (username == null) username = "99999999-004";

            return new EasyPrincipal()
            {
                identity = new EasyIdentity() { 
                    Name = username,
                },
                Claims = new List<Claim>() { 
                    new Claim(EasyClaimTypes.RetailerClaims.RetailerName, "lightds"),
                    new Claim(EasyClaimTypes.RetailerClaims.RetailerVoId, "99999999")
                },
                Roles = "user".Split(';').ToList()
            };
        }

        public static EasyPrincipal FromContext(HttpContext context) {
            var jwt = new JwtSecurityTokenHandler();

            EasyPrincipal p = new EasyPrincipal()
            {
                identity = new EasyIdentity(),
                Roles = new List<string>()
            };

            if (context.Request.Headers.ContainsKey(Constants.Security.Token))
            {
                return FromToken(context.Request.Headers[Constants.Security.Token]);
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

                if (c.Type == ClaimTypes.Name)
                {
                    p.identity.Name = c.Value;
                    p.identity.IsAuthenticated = true;
                }
            }

            return p;
        }

        public static EasyPrincipal Test(string name) {
            var p = new EasyPrincipal() { 
                Roles = "user".Split(';').ToList()
            };

            p.identity = new EasyIdentity()
            {
                Name = name
            };

            return p;
        }

        public IEnumerable<Claim> GetClaims() {
            List<Claim> res = new List<Claim>();

            res.Add(new Claim(ClaimTypes.Name, this.identity.Name));

            foreach(var r in this.Roles)
                res.Add(new Claim(ClaimTypes.Role, r));

            return res;
        }

        string GetClaimValue(string key) {
            if (this.Claims != null)
            {
                var c = this.Claims.Where(c => c.Type == key).FirstOrDefault();

                return c != null ? c.Value : null;
            }

            return null;
        }

        public string RetailerName {
            get {
                return this.GetClaimValue(EasyClaimTypes.RetailerClaims.RetailerName);
            }
        }

        public string VoId
        {
            get
            {
                return this.GetClaimValue(EasyClaimTypes.RetailerClaims.RetailerVoId);
            }
        }
    }

    public class EasyIdentity : IIdentity
    {
        [JsonIgnore]
        public string AuthenticationType { get; set; }

        public bool IsAuthenticated { get; set; }

        public string Name { get; set; }
    }
}
