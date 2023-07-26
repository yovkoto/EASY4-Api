namespace Light.Easy.Osf.Domain.AddressModels
{
    using System.Collections.Generic;
    using Light.Easy.Osf.Domain.Common;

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
