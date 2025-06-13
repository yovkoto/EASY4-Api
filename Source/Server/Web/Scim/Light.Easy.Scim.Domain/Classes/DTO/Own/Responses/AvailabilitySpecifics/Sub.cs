namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics
{
    using System.Collections.Generic;

    public class Sub
    {
        public string Id { get; set; }
        public List<SubDependency> Requires { get; set; }
        public List<SubDependency> Disallows { get; set; }
    }
}
