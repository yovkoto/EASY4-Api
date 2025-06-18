namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Responses
{
    using Light.Easy.Scim.Domain.Classes.DTO.DB;
    using System.Collections.Generic;

    public class UserDto : Account
    {
        public List<AccessRight> Groups { get; set; }
    }
}
