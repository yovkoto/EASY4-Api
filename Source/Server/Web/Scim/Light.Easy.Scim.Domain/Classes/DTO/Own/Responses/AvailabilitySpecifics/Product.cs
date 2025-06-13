namespace Light.Easy.Scim.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics
{
    using System.Collections.Generic;

    public class Product
    {
        public string Id { get; set; }

        public List<ProductType> ProductTypes { get; set; }
    }
}
