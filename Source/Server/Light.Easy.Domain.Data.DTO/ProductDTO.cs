namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Services.Mapping;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class ProductDTO : Base.BaseModel<string>, IMapFrom<Product>
    {
        [JsonProperty("hardware")]
        public List<HardwareDTO> Hardware { get; set; } = new List<HardwareDTO>();
    }
}
