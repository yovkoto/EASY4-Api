namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class BrandDTO : BaseModel<string>, IMapFrom<Brand>, IContainsError, IBusObject, ICacheable
    {
        [JsonProperty("products")]
        public List<ProductDTO> Products { get; set; } = new List<ProductDTO>();

        public string Key {
            get {
                return $"{this.id}:portfolio";
            }
        }
    }
}
