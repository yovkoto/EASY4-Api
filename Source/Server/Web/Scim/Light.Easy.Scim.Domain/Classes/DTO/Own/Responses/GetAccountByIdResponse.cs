namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Responses
{
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using System.Collections.Generic;

    public class GetAccountByIdResponse : ScimAccountDto
    {
        public List<string> Groups { get; set; }
    }
}
