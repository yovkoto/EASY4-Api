namespace Light.Easy.Scim.Domain.Classes.Versioning
{
    public class PropertyDefinition
    {
        public string Name { get; set; }
        public bool IsDisabledForCreate { get; set; } = false;
        public bool IsDisabledForUpdate { get; set; } = false;

        public string[] IsRestrictedToValues { get; set; }
        public string[] AlsoKnownAs {  get; set; }
        public string[] PreviouslyKnownAs {  get; set; }
    }
}
