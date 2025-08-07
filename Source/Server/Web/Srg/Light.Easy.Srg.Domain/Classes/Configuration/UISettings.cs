namespace Light.Easy.Srg.Domain.Classes.Configuration
{
    using System.Collections.Generic;

    public class UISettings
    {
        public Dictionary<string, UIConnectorConfiguration> Connectors { get; set; } 
            = new Dictionary<string, UIConnectorConfiguration>()
        { 
            {"availability", new UIConnectorConfiguration() } ,
            {"srb", new UIConnectorConfiguration() } 
        };
    }
}
