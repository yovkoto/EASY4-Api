namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Data.DTO.Base;
    using System;
    public class PropertyDTO : BaseModel<string>
    {
        public string Value { get; set; }
    }

    //public class PropertyTreeAttribute : Attribute
    //{
    //    public string Path { get; set; }
    //}
}