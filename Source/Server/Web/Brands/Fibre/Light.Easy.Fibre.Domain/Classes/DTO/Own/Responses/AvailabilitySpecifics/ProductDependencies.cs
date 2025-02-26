namespace Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics
{
    public class ProductDependencies
    {
        public string Id { get; set; }
        public List<ProductDependency>? Requires { get; set; }
        public List<ProductDependency>? Disallows { get; set; }
    }
}
