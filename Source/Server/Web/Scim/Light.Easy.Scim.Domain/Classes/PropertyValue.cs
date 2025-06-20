namespace Light.Easy.Scim.Domain.Classes
{
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using System.Runtime.CompilerServices;

    public class PropertyValue
    {
        public string Name { get; set; }
        public string Value { get; set; }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyValue FromDto(AccountAlterationRequest accountAlterationDto)
        {
            return new PropertyValue
            {
                Name = accountAlterationDto.PropertyName,
                Value = accountAlterationDto.Value
            };
        }
    }
}
