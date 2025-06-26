namespace Light.Easy.Scim.Domain.Enumerations
{
    using System.Runtime.Serialization;

    public enum AlterationTypes
    {
        Unknown = 0,

        [EnumMember(Value = "add")]
        Add = 1,

        [EnumMember(Value = "replace")]
        Replace = 2,

        [EnumMember(Value = "remove")]
        Remove = 3
    }
}
