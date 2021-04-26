namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Data.DTO.Base;

    public class PropertyDTO : BaseModel<string>
    {
        public string Value { get; set; }
    }
}
