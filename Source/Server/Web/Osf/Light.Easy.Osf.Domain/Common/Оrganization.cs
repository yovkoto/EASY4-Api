namespace Light.Easy.Osf.Domain.Common
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Оrganization
    {
        public string Id { get; set; }

        public string Name { get; set; }

        //key-value struct dynamic or dictanory can be used
        //public Dictionary<string, string> partyCharacteristic { get; set; }
        public dynamic partyCharacteristic { get; set; }
    }
}
