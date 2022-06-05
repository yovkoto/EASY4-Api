namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Data.Base;

    public class PropertyType : BaseEntity<int>
    {
        public int? ParentId { get; set; }

        public string Name { get; set; }

        public string Type { get; set; }
    }
}
