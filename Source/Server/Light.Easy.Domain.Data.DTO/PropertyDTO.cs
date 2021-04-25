using Light.Easy.Domain.Data.DTO.Base;

namespace Light.Easy.Domain.Data.DTO
{
    public class PropertyDTO : BaseModel<string>
    {
        public string Value { get; set; }
    }
}
