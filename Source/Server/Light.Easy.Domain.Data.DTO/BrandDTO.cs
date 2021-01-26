namespace Light.Easy.Domain.Data.DTO
{
    using AutoMapper;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class BrandDTO : BaseModel<string>, IMapFrom<Brand>
    {
        [JsonProperty("products")]
        public List<ProductDTO> Products { get; set; } = new List<ProductDTO>();
    }
}
