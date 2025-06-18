namespace Light.Easy.Scim.Domain.enums
{
    using System.Runtime.Serialization;

    public enum AccountStatus
    {
        [EnumMember(Value = "active")]
        Active,

        [EnumMember(Value = "deleted")]
        Deleted,

        [EnumMember(Value = "disabled")]
        Disabled
    }

}
