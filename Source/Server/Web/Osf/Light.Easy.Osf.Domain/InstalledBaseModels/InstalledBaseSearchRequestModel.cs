namespace Light.Easy.Osf.Domain.InstalledBaseModels
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class InstalledBaseSearchRequestModel : IOsfRequestModel
    {
        public string id { get; set; }

        public string originator { get; set; }

        public string correlationId { get; set; }

        public string phoneNumber { get; set; }
    }
}

