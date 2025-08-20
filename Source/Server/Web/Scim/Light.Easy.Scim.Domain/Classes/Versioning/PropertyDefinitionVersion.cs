namespace Light.Easy.Scim.Domain.Classes.Versioning
{
    using System.Collections.Generic;

    public class PropertyDefinitionVersion
    {
        public int Version { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        
        public PropertyDefinition[] Required { get; set; }
        public PropertyDefinition[] Optional { get; set; }
    }
}



//RequiredFields = ["external_id", "username", "surname", "firstname", "email", "password", "user_type_id"],
//OptionalFields = ["betreiber_id", "active", "anrede"],
//FieldAliases = new System.Collections.Generic.Dictionary<string, string>()
//{ {"Field", "Alias"}}