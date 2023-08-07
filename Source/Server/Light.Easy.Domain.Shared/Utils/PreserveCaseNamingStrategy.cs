namespace Light.Easy.Domain.Shared.Utils
{
    using Newtonsoft.Json.Serialization;

    public class PreserveCaseNamingStrategy : NamingStrategy
    {
        protected override string ResolvePropertyName(string name)
        {
            return name; // Return the name as is without any modification
        }
    }
}
