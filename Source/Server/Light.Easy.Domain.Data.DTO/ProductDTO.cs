namespace Light.Easy.Domain.Data.DTO
{
<<<<<<< HEAD
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class ProductDTO : IdName
    {
        [JsonProperty("hardware")]
        public List<HardwareDTO> Hardware { get; set; } = new List<HardwareDTO>();

        public ProductDTO(string id, string name) : base(id, name)
        { }
=======
    using Light.Easy.Domain.Services.Mapping;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class ProductDTO : Base.BaseModel<string>, IMapFrom<Product>
    {
        [JsonProperty("hardware")]
        public List<HardwareDTO> Hardware { get; set; } = new List<HardwareDTO>();
>>>>>>> sample-saga
    }
}
