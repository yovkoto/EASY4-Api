namespace Light.Easy.Domain.Data.DTO
{
<<<<<<< HEAD
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class BrandDTO : IdName
    {
        [JsonProperty("products")]
        public List<ProductDTO> Products { get; set; } = new List<ProductDTO>();

        public BrandDTO(string id, string name) : base(id, name)
        { }
=======
    using AutoMapper;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class BrandDTO : BaseModel<string>, IMapFrom<Brand>
    {
        [JsonProperty("products")]
        public List<ProductDTO> Products { get; set; } = new List<ProductDTO>();
>>>>>>> sample-saga
    }
}
