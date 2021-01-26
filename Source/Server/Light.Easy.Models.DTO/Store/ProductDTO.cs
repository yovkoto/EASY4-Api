namespace Light.Easy.Models.DTO.Store
{
    using Light.Easy.Shared.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class ProductDTO : IdName
    {
        [JsonProperty("hardware")]
        public List<HardwareDTO> Hardware { get; set; } = new List<HardwareDTO>();

        public ProductDTO(string id, string name) : base(id, name)
        { }
    }
}
