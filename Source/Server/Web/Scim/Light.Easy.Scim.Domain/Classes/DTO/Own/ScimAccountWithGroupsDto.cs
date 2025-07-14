namespace Light.Easy.Scim.Domain.Classes.DTO.Own
{
    using System.Collections.Generic;

    public class ScimAccountWithGroupsDto : ScimAccountDto
    {
        public List<string> Groups { get; set; }
    }
}
