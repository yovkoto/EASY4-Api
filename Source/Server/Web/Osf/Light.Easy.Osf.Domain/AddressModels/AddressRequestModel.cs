namespace Light.Easy.Osf.Domain.AddressModels
{
    using System;
    using System.Runtime.Serialization;
    using Light.Easy.Osf.Domain.Base;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class AddressRequestModel : BaseOsfRequestModel
    {
        public string street { get; set; }

        public string city { get; set; }

        public string zip { get; set; }

        public string streetNumber { get; set; }
    }
}
