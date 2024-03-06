namespace Light.Easy.Tests.Common
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Security;
    using Microsoft.IdentityModel.JsonWebTokens;
    using Microsoft.IdentityModel.Tokens;
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using Xunit;

    public class EasyPrincipalTests
    {
        const string IdToken = "eyJ0eXAiOiJKV1QiLCJhbGciOiJSUzI1NiIsImtpZCI6IjYxMWFkYjE4YzBlMTA4NjQ5YTAwMzRjODdkNjI3NjJmIn0.eyJpc3MiOiJodHRwczovL2Vhc3k0LXNzby50cmFkZWxpZ2h0Lm5ldCIsImlhdCI6MTY5Mjc5NjY1MywianRpIjoiMWE0YWNkMWMxOGNhYTUxYjYwYzg2NDIzYWVmMTYxYWQxODRjZjc5NDQxOWZkZTUzYTRlZTM4ZGNjYWJhOWE5NDE1NWJkNGFhMzAxYWY2MDYiLCJhdWQiOiJfZmNlNTkyMGIyYmZmMGU3MmJmMzIzNmY2NTU1N2Y0NmM3MzNiODk0MmUwIiwibmJmIjoxNjkyNzk2NjUzLCJleHAiOjE2OTI4Mzk4NTMsInN1YiI6Ijk5OTk5OTk5LTAwNCIsImF0X2hhc2giOiJFcm9jeVdQSzMzVk85T3poenRpbTRBIiwic2lkIjoiY2V0ZTBoa2JtYzJhcmF2MDU3MWp2dWRudGIiLCJhZGRyZXNzIjpbXSwiaHR0cDovL3NjaGVtYXMub3RlbG8uZGUvY2xhaW1zL3Byb2ZpbGUvc3RzL3NsaWRpbmctc2Vzc2lvbi1saWZldGltZSI6IjAyOjAwOjAwIiwiaHR0cDovL3NjaGVtYXMub3RlbG8uZGUvY2xhaW1zL3Byb2ZpbGUvc3RzL3JlbWFpbmluZy1wYXNzd29yZC1saWZldGltZSI6MTMsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3N0cy91c2VyLXR5cGUiOjEsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL3NpZCI6ImEyMDgyMGMzLTdkMzAtNDI2NC0yOTE5LTA4ZGJhMzAzNjdjYSIsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL3N5c19pZCI6MjExMiwiaHR0cDovL3NjaGVtYXMueG1sc29hcC5vcmcvd3MvMjAwNS8wNS9pZGVudGl0eS9jbGFpbXMvbmFtZSI6Ijk5OTk5OTk5LTAwNCIsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL2VtYWlsYWRkcmVzcyI6ImtyYXN0YW4ucGV0cm92QGxpZ2h0ZHMuZGUiLCJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL2F1dGhlbnRpY2F0aW9ubWV0aG9kIjoiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2F1dGhlbnRpY2F0aW9ubWV0aG9kL3Bhc3N3b3JkIiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9hdXRoZW50aWNhdGlvbmluc3RhbnQiOiIyMy0wOC0yM0dNVDAxOjE3OjMyLjAwMDAiLCJodHRwOi8vc2NoZW1hcy5vdGVsby5kZS9jbGFpbXMvcHJvZmlsZS92by9lbXBsb3llZS9lbXBsb3llZV9pZCI6Ijk5OTk5OTk5LTAwNCIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL2VtcGxveWVlL2ZpcnN0bmFtZSI6IlN0ZWZhbm5uIiwiaHR0cDovL3NjaGVtYXMub3RlbG8uZGUvY2xhaW1zL3Byb2ZpbGUvdm8vZW1wbG95ZWUvc3VybmFtZSI6Ik1pY2hldiIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL3ZvaWQiOiI5OTk5OTk5OSIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL2Zudm9pZCI6Ijk3MTQ5OTk4IiwiaHR0cDovL3NjaGVtYXMub3RlbG8uZGUvY2xhaW1zL3Byb2ZpbGUvdm8vdnBrbiI6IlBNMDE5NTAxIiwiaHR0cDovL3NjaGVtYXMub3RlbG8uZGUvY2xhaW1zL3Byb2ZpbGUvdm8vdW5pdHlTYWxlc0lkIjoiNDkxMDg4NSIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL3ZvaWQtbGV2ZWwiOjIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL3N0YXR1cy1jb2RlIjoiQUsiLCJodHRwOi8vc2NoZW1hcy5vdGVsby5kZS9jbGFpbXMvcHJvZmlsZS92by9uYW1lIjoic3Rldm8gKyBnb2dvIiwiaHR0cDovL3NjaGVtYXMub3RlbG8uZGUvY2xhaW1zL3Byb2ZpbGUvdm8vc3RyZWV0IjoiTWVpw59uZSAyMjIiLCJodHRwOi8vc2NoZW1hcy5vdGVsby5kZS9jbGFpbXMvcHJvZmlsZS92by9wb3N0YWwtY29kZSI6IjAxNDQ1IiwiaHR0cDovL3NjaGVtYXMub3RlbG8uZGUvY2xhaW1zL3Byb2ZpbGUvdm8vY2l0eSI6IlJhZGViZXVsIiwiaHR0cDovL3NjaGVtYXMueG1sc29hcC5vcmcvd3MvMjAwNS8wNS9pZGVudGl0eS9jbGFpbXMvcm9sZWtleSI6IkjDpG5kbGVyIC9SZWFkT25seSIsImh0dHA6Ly9zY2hlbWFzLm1pY3Jvc29mdC5jb20vd3MvMjAwOC8wNi9pZGVudGl0eS9jbGFpbXMvcm9sZSI6WyJYVE5EX1Nob3BNYW5hZ2VyIiwiVGVtb0RlYWxlciIsIlNtc1NlbmRlciIsIlBvcnRhbEFkbWluaXN0cmF0b3IiLCJFM19FUE0iLCJFM19Vc2VyIiwiWFRORF9Qcm9kdWt0YmVzdGVsbHVuZyJdfQ.IzhSxMaKDOSPQx63m1MeU02ywNS7igExBWrBwcv8fzWHEVojEpdjINSosVbiJX1TsvXlo6cHlaX_fC8VdAMvK9VhrjO4c80jQT0bqG0fEBr1amJaYy5io2AQONNIueY_VOAeQ2sz5EeSdQfOoQpFUhbBeoSREgxuXxt0ZxxKAa0";

        [Fact]
        public void EasyPrincipal_GetToken()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));
            
            // Assert
            Assert.NotNull(p.VoId);

            string newToken = EasyPrincipal.GetToken(p);
            Assert.NotNull(newToken);
        }


        [Fact]
        public void EasyPrincipal_CreatedFromToken_ReturnsValidVoId()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.NotNull(p.VoId);
        }

        [Fact]
        public void EasyPrincipal_IsInRoleE3User_ReturnsTrue()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.True(p.IsInRole(Roles.E3User));
        }

        [Fact]
        public void EasyPrincipal_UnitySalesId_ReturnsNotNull()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.NotNull(p.UnitySalesId);
        }

        [Fact]
        public void EasyPrincipal_Username_ReturnsNotNull()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.NotNull(p.Username);
        }

        [Fact]
        public void EasyPrincipal_Vpkn_ReturnsNotNull()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.NotNull(p.VPKN);
        }

        [Fact]
        public void EasyPrincipal_InAnyRole_ReturnsTrue()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.True(p.InAnyRole(Roles.E3User));
        }

        [Fact]
        public void EasyPrincipal_Firstname_ReturnsNotNull()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.NotNull(p.Firstname);
        }

        [Fact]
        public void EasyPrincipal_Surname_ReturnsNotNull()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.NotNull(p.Surname);
        }

        [Fact]
        public void EasyPrincipal_IsDealer_ReturnsTrue()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.True(p.IsDealer);
        }

        [Fact]
        public void EasyPrincipal_FnVoid_ReturnsNotNull()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.NotNull(p.FnVoid);
        }

        [Fact]
        public void EasyPrincipal_Identity_Username_ReturnsNotNull()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.NotNull(p.Identity.Name);
        }

        [Fact]
        public void EasyPrincipal_Identity_NameClaimType_IsCorrect()
        {

            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.True((p.Identity as ClaimsIdentity).NameClaimType == ClaimsIdentity.DefaultNameClaimType);
        }

        [Fact]
        public void EasyPrincipal_Identity_RoleClaimType_IsCorrect()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.True((p.Identity as ClaimsIdentity).RoleClaimType == ClaimsIdentity.DefaultRoleClaimType);
        }

        [Fact]
        public void EasyPrincipal_Identity_HasClaim_ReturnsTrue()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.True((p.Identity as ClaimsIdentity).HasClaim(x => x.Type == ClaimsIdentity.DefaultNameClaimType));
        }

        [Fact]
        public void EasyPrincipal_Identity_HasClaimWithValue_ReturnsTrue()
        {
            var token = new JsonWebTokenHandler().ReadJsonWebToken(IdToken);

            var p = new EasyPrincipal(new EasyIdentity(token.Claims, "Cookies"));

            // Assert
            Assert.True((p.Identity as ClaimsIdentity).HasClaim(x => x.Type == ClaimsIdentity.DefaultNameClaimType));
        }
    }
}
