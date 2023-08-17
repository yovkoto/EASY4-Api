namespace Light.Easy.Domain.Security
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Security.Claims;

    [DataContract]
    public class PrincipalDTO
    {
        [DataMember]
        public IEnumerable<Claim> Claims { get; set; } = new List<Claim>();

        [DataMember]
        public string Username { get; set; } = string.Empty;

        [DataMember]
        public string RetailerName { get; set; }

        [DataMember]
        public string Firstname { get; set; } = string.Empty;

        [DataMember]
        public string Surname { get; set; } = string.Empty;

        [DataMember]
        public string VoId { get; set; }

        [DataMember]
        public string VPKN { get; set; }

        [DataMember]
        public string UnitySalesId { get; set; } = string.Empty;

        [DataMember]
        public bool IsDealer { get; set; }
    }
}
