namespace Light.Easy.Domain.Shared.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Newtonsoft.Json.Serialization;

    public class PreserveCaseNamingStrategy : NamingStrategy
    {
        protected override string ResolvePropertyName(string name)
        {
            return name; // Return the name as is without any modification
        }
    }
}
