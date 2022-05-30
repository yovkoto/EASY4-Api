namespace Light.Easy.Osf.Domain.AddressModels
{
    using Light.Easy.Osf.Domain.Common;
    using System;
    using System.Collections.Generic;
    using System.Text;


    public class AddressResponseModel : OsfErrorRequestModel
    {
        public class City
        {
            public int id { get; set; }
            public string zip { get; set; }
            public string city { get; set; }
        }

        public List<City> cities { get; set; }

    }

}
