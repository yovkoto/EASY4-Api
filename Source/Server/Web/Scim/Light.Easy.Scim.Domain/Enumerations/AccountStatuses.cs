using System.Runtime.Serialization;

namespace Light.Easy.Scim.Domain.Enumerations
{
    public enum AccountStatuses
    {
        [EnumMember(Value = "active")]
        Active,

        [EnumMember(Value = "deleted")]
        Deleted,

        [EnumMember(Value = "disabled")]
        Disabled
    }
}
