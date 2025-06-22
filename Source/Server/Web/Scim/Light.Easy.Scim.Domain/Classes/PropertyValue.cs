namespace Light.Easy.Scim.Domain.Classes
{
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using System;
    using System.Runtime.CompilerServices;

    public class PropertyValue
    {
        public string Name { get; set; }
        public string Value { get; set; }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static PropertyValue FromDto(AccountAlterationRequest accountAlterationDto)
        {
            var rawPropName = accountAlterationDto.PropertyName;

            if (!rawPropName.StartsWith("/"))
            {
                throw new Exception("Incorrect path format.");
            }

            return new PropertyValue
            {
                Name = rawPropName.Remove(0, 1), //Remove the leading slash.
                Value = accountAlterationDto.Value
            };
        }
    }
}
