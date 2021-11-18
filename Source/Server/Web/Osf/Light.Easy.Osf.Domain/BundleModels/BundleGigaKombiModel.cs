namespace Light.Easy.Osf.Domain.BundleModels
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class BundleGigaKombiModel : BundleRequestModel
    {
        public string Msisdn { get; set; }

        public Easy.Domain.Shared.Models.Tree Selection { get; set; }
    }
}
