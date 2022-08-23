namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Services.Mapping;

    public class OsfPropertyMapDTO : IMapFrom<OsfPropertyMap>
    {
        public string TargetId { get; set; }

        public int CsType { get; set; }

        public string SourceId { get; set; }
    }
}
