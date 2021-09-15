namespace Light.Easy.Osf.Domain.BundleModels
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class BundleRequestModel : IOsfRequestModel
    {
        public string correlationId { get; set; }

        public string originator { get; set; }
    }
}
