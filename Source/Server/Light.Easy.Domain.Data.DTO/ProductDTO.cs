namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Services.Mapping;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class ProductDTO : Base.BaseModel<string>, IMapFrom<Product>
    {
        public string osfKey { get; set; }

        public List<HardwareDTO> hardware { get; set; } = new List<HardwareDTO>();
    }
}
