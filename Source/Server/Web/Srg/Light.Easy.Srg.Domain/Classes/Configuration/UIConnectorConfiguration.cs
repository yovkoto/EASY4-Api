namespace Light.Easy.Srg.Domain.Classes.Configuration
{
    using Light.Easy.Domain.Common.Enums;
    using System.Collections.Generic;

    public class UIConnectorConfiguration
    {
        public bool Enabled { get; set; } = false;
        public List<ERequestType> RoutedRequestTypes { get; set; } = [];

        public List<int> RoutedRequestTypesN => RoutedRequestTypes.ConvertAll(x => (int)x);
    }
}
