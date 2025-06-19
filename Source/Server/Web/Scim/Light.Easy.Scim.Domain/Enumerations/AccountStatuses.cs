namespace Light.Easy.Scim.Domain.Enumerations
{
    using System.Runtime.Serialization;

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
