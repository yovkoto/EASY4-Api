namespace Light.Easy.Domain.Security
{
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Security.Claims;
    using System.Security.Principal;

    public class EasyIdentity : ClaimsIdentity
    {
        public EasyIdentity()
            : base()
        {
        }

        public EasyIdentity(ClaimsIdentity other)
            : base(other)
        {
        }

        public EasyIdentity(IIdentity identity)
                    : base(identity)
        {
        }

        public EasyIdentity(string authenticationType)
            : base(authenticationType)
        {
        }

        public EasyIdentity(System.IO.BinaryReader reader)
            : base(reader)
        {
        }

        public EasyIdentity(SerializationInfo serializationInfo)
            : base(serializationInfo)
        {
        }

        public EasyIdentity(IEnumerable<Claim> claims)
            : base(claims)
        {
        }

        public EasyIdentity(IIdentity identity, IEnumerable<Claim> claims)
                    : base(identity, claims)
        {
        }

        public EasyIdentity(SerializationInfo serializationInfo, StreamingContext context)
                    : base(serializationInfo, context)
        {
        }

        public EasyIdentity(IEnumerable<Claim> claims, string authenticationType)
                    : base(claims, authenticationType)
        {
        }

        public EasyIdentity(string authenticationType, string nameType, string roleType)
                    : base(authenticationType, nameType, roleType)
        {
        }

        public EasyIdentity(IEnumerable<Claim> claims, string authenticationType, string nameType, string roleType)
            : base(claims, authenticationType, nameType, roleType)
        {
        }

        public EasyIdentity(IIdentity identity, IEnumerable<Claim> claims, string authenticationType, string nameType, string roleType)
            : base(identity, claims, authenticationType, nameType, roleType)
        {
        }
    }
}
