namespace Light.Easy.Osf.Domain.AddressModels
{
    using Light.Easy.Osf.Domain.Common;
    using System;
    using System.Collections.Generic;
    using System.Text;


    public class AddressResponseModel : OsfErrorRequestModel
    {
        public AddressSearch Addresses { get; set; }
    }
    public class AddressSearch
    {
        public string street { get; set; }

        public string city { get; set; }

        public string zip { get; set; }
    }
}
