using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
using System.Collections.Generic;

namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Responses
{
    public class GetAccountResponse : ScimAccountDto
    {
        public List<string> Groups { get; set; }
    }
}
