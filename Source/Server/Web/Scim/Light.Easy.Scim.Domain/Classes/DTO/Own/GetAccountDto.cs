namespace Light.Easy.Scim.Domain.Classes.DTO.Own
{
    using Light.Easy.Scim.Domain.Classes.DTO.Own.Requests;
    using System.Collections.Generic;

    public class GetAccountDto : UpdateAccountRequest
    {
        public List<string> Groups { get; set; }
    }
}
