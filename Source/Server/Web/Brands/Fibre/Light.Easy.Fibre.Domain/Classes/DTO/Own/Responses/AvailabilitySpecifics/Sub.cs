namespace Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics
{
    public class Sub
    {
        public string Id { get; set; }
        public List<SubDependency>? Requires { get; set; }
        public List<SubDependency>? Disallows { get; set; }
    }
}
