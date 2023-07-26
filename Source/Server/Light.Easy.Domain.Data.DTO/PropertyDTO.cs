namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;

    public class PropertyDTO : BaseModelContext<int>, IMapFrom<ProductProperty>, IContainsError
    {
        public string Value { get; set; }

        public int PropertyId { get; set; }

        public int ProductId { get; set; }

    }

    // public class PropertyTreeAttribute : Attribute
    // {
    //    public string Path { get; set; }
    // }
}