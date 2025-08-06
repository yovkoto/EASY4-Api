namespace Light.Easy.Srg.Domain.Classes.Config
{
    using Light.Easy.Domain.Common.Enums;
    using System.Collections.Generic;

    public class SRBConfiguration
    {
        public bool Enabled { get; set; } = false;
        public List<ERequestType> RoutedRequestTypes { get; set; } = [];
    }
}
