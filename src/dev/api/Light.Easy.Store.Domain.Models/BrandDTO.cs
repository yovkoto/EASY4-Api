namespace Light.Easy.Store.Domain.DTO
{
    using Light.Easy.Shared.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class BrandDTO : IdName
    {
        [JsonProperty("products")]
        public List<ProductDTO> Products { get; set; } = new List<ProductDTO>();

        public BrandDTO(string id, string name) : base(id, name)
        { }
    }
}
