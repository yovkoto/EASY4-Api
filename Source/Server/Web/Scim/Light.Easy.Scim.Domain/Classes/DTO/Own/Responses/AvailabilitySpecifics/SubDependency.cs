namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics
{
    using System.Collections.Generic;

    public class SubDependency
    {
        public string ProductTypeId { get; set; }
        public List<string> Subs { get; set; }
    }
}
