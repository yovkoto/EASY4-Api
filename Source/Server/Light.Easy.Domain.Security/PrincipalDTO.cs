namespace Light.Easy.Domain.Security
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using System.Security.Claims;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;

    [DataContract]
    public class PrincipalDTO
    {
        public EasyIdentity identity { get; set; }

        public IEnumerable<Claim> Claims { get; set; }

        public string? Username { get; set; }

        public string RetailerName { get; set; }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public string VoId { get; set; }

        public string VPKN { get; set; }

        public string UnitySalesId { get; set; }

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

        string? GetClaimValue(string key)
        {
            if (this.Claims != null)
            {
                var c = this.Claims.Where(c => c.Type == key).FirstOrDefault();

                return c?.Value;
            }

            return null;
        }
    }
}
