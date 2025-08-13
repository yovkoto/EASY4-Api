namespace Light.Easy.Srg.Domain.Classes.Configuration
{
    using Light.Easy.Domain.Common.Enums;
    using Newtonsoft.Json;
    using System.Collections.Generic;

    public class UIConnectorConfiguration
    {
        public bool Enabled { get; set; } = false;

        [JsonIgnore]
        public List<ERequestType> ERoutedRequestTypes { get; set; } = [];

        public List<int> RoutedRequestTypes => ERoutedRequestTypes.ConvertAll(x => (int)x);
    }
}
